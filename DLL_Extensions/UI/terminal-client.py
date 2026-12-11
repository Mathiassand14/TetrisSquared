import codecs, os, socket, sys, select, termios, time, tty

s = socket.create_connection(('127.0.0.1', int(sys.argv[1])))

decoder = codecs.getincrementaldecoder('utf-8')('replace')

def show(data:bytes):
    text = decoder.decode(data)
    if text:
        sys.stdout.write(text)
        sys.stdout.flush()

actionMap = {
    b"\x20": 'drop',                              # Mellemrum: slip brikken helt ned
    b"\x0d": 'place_here',                        # Enter (CR): placer brikken her
    b"\x0a": 'place_here',                        # Enter (LF): placer brikken her
    b"\x63": 'hold',                              # C: gem eller byt hold-brikken
    b"\x70": 'pause',                             # P: pause eller fortsæt
    b"\x1b": 'quit',                              # Esc: afslut spillet
    b"\x77": 'rotate_right',                      # W: rotér mod højre
    b"\x61": 'left',                              # A: flyt mod venstre
    b"\x73": 'down',                              # S: flyt ned
    b"\x64": 'right',                             # D: flyt mod højre
    b"\x71": 'rotate_left',                       # Q: rotér mod venstre
    b"\x65": 'rotate_right',                      # E: rotér mod højre
    b"\x1b\x5b\x31\x35\x7e": 'save',              # F5: udløs Save-event
    b"\x6c": 'load',                              # L: udløs Load-event
    b"\x1b\x5b\x41": 'rotate_right',              # Pil op: rotér mod højre
    b"\x1b\x5b\x31\x3b\x32\x41": 'rotate_left',   # Shift + pil op: rotér mod venstre
    b"\x1b\x5b\x42": 'down',                      # Pil ned: flyt ned
    b"\x1b\x5b\x31\x3b\x32\x42": 'fine_down',     # Shift + pil ned: flyt et felt ned
    b"\x1b\x5b\x43": 'right',                     # Pil højre: flyt mod højre
    b"\x1b\x5b\x31\x3b\x32\x43": 'fine_right',    # Shift + pil højre: flyt et felt mod højre
    b"\x1b\x5b\x44": 'left',                      # Pil venstre: flyt mod venstre
    b"\x1b\x5b\x31\x3b\x32\x44": 'fine_left',     # Shift + pil venstre: flyt et felt mod venstre
}

def findAction(data:bytes, final:bool = False) -> tuple[list[str], bytes]:
    actions:list[str] = []

    for key, action in actionMap.items():
        if data == key:
            actions.append(action)
            data = data[len(key):]
            break
    else:
        keys = sorted(actionMap.keys(), key=len, reverse=True)
        for key in keys:
            if data.startswith(key):
                actions.append(actionMap[key])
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
