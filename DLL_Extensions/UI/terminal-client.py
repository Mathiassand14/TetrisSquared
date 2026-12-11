import codecs, os, socket, sys, select, termios, time, tty

s = socket.create_connection(('127.0.0.1', int(sys.argv[1])))

decoder = codecs.getincrementaldecoder('utf-8')('replace')

def show(data:bytes):
    text = decoder.decode(data)
    if text:
        sys.stdout.write(text)
        sys.stdout.flush()

class _ActionKey:
    def __init__(self, action:str):
        self.action = action
        self.SHIFT: _ActionKey = self
    def __str__(self):
        return self.action

class ACTIONS:
    
    class SETTINGS:
        HOLD  = _ActionKey('hold')
        PAUSE = _ActionKey('pause')
        QUIT  = _ActionKey('quit')
        SAVE  = _ActionKey('save')
        LOAD  = _ActionKey('load')
    
    class MOVE:
        LEFT  = _ActionKey("left")
        RIGHT = _ActionKey("right")
        DOWN  = _ActionKey("down")
        class FINE:
            LEFT  = _ActionKey("fine_left")
            RIGHT = _ActionKey("fine_right")
            DOWN  = _ActionKey("fine_down")
        # connect normal and fine move actions across SHIFT attribute
        LEFT.SHIFT = FINE.LEFT
        RIGHT.SHIFT = FINE.RIGHT
        DOWN.SHIFT = FINE.DOWN
        FINE.LEFT.SHIFT = LEFT
        FINE.RIGHT.SHIFT = RIGHT
        FINE.DOWN.SHIFT = DOWN
    
    class ROTATE:
        LEFT  = _ActionKey("rotate_left")
        RIGHT = _ActionKey("rotate_right")
        # connect opposite rotate actions across SHIFT attribute
        LEFT.SHIFT  = RIGHT
        RIGHT.SHIFT = LEFT
    
    class PLACE:
        HERE  = _ActionKey('place_here')
        DROP  = _ActionKey('drop')
        # connect both place actions across SHIFT attribute
        HERE.SHIFT  = DROP
        DROP.SHIFT  = HERE


actionMap = {
    # Place actions
    b"\x20": ACTIONS.PLACE.DROP,                        # Mellemrum: slip brikken helt ned
    b"\x0d": ACTIONS.PLACE.HERE,                        # Enter (CR): placer brikken her
    b"\x0a": ACTIONS.PLACE.HERE,                        # Enter (LF): placer brikken her
    
    b"\x63": ACTIONS.SETTINGS.HOLD,                     # C: gem eller byt hold-brikken
    b"\x70": ACTIONS.SETTINGS.PAUSE,                    # P: pause eller fortsæt
    b"\x1b": ACTIONS.SETTINGS.QUIT,                     # Esc: afslut spillet
    
    # wasd
    b"\x77": ACTIONS.ROTATE.RIGHT,                      # W: rotér mod højre
    b"\x61": ACTIONS.MOVE.LEFT,                         # A: flyt mod venstre
    b"\x73": ACTIONS.MOVE.DOWN,                         # S: flyt ned
    b"\x64": ACTIONS.MOVE.RIGHT,                        # D: flyt mod højre
    b"\x71": ACTIONS.ROTATE.LEFT,                       # Q: rotér mod venstre
    b"\x65": ACTIONS.ROTATE.RIGHT,                      # E: rotér mod højre
    
    b"\x6c": ACTIONS.SETTINGS.LOAD,                     # L: udløs Load-event
    
    #escape sequences for function keys and arrow keys
    b"\x1b\x5b\x31\x35\x7e": ACTIONS.SETTINGS.SAVE,     # F5: udløs Save-event
    b"\x1b\x5b\x41": ACTIONS.ROTATE.RIGHT,              # Pil op: rotér mod højre
    b"\x1b\x5b\x42": ACTIONS.MOVE.DOWN,                 # Pil ned: flyt ned
    b"\x1b\x5b\x43": ACTIONS.MOVE.RIGHT,                # Pil højre: flyt mod højre
    b"\x1b\x5b\x44": ACTIONS.MOVE.LEFT,                 # Pil venstre: flyt mod venstre
}
newActions:dict[bytes, _ActionKey] = {}

# automatically add SHIFT variants for alphabetic keys
for key in actionMap:
    if len(key) != 1:
        continue
    if key not in range(ord('A'), ord('Z')+1) and key not in range(ord('a'), ord('z')+1):
        continue
    if key.upper() not in actionMap:
        newActions[key.upper()] = actionMap[key].SHIFT
    if key.lower() not in actionMap:
        newActions[key.lower()] = actionMap[key].SHIFT
# automatically add SHIFT variants for escape sequences starting with ESC [
for key in actionMap:
    if key.startswith(b"\x1b\x5b"):
        newActions[key.replace(b"\x1b\x5b", b"\x1b\x5b\x31\x3b\x32")] = actionMap[key].SHIFT
actionMap.update(newActions)

def findAction(data:bytes, final:bool = False) -> tuple[list[str], bytes]:
    actions:list[str] = []

    for key, action in actionMap.items():
        if data == key:
            actions.append(str(action))
            data = data[len(key):]
            break
    else:
        keys = sorted(actionMap.keys(), key=len, reverse=True)
        for key in keys:
            if data.startswith(key):
                actions.append(str(actionMap[key]))
                data = data[len(key):]
                break
        else:
            data = data[1:]
    return actions, data if not final else b""

fd = sys.stdin.fileno()
old = termios.tcgetattr(fd)
try:
    tty.setcbreak(fd)
    pendingInput = b""
    inputDeadline = None
    while True:
        timeout = None if inputDeadline is None else max(0, inputDeadline - time.monotonic())
        readable, _, _ = select.select([s, fd], [], [], timeout)
        if fd in readable:
            data = os.read(fd, 4096)
            if not data:
                break
            pendingInput += data
            inputDeadline = time.monotonic() + 0.05
        sendActions, pendingInput = findAction(
            pendingInput, final=inputDeadline is not None and time.monotonic() >= inputDeadline)
        if not pendingInput:
            inputDeadline = None
        for action in sendActions:
            s.sendall((action + '\n').encode('utf-8'))
        if s in readable:
            chunk = s.recv(4096)
            if not chunk:
                break
            show(chunk)
finally:
    termios.tcsetattr(fd, termios.TCSADRAIN, old)
