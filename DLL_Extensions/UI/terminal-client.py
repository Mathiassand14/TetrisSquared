import codecs, os, socket, sys, select, termios, tty

s = socket.create_connection(('127.0.0.1', int(sys.argv[1])))

decoder = codecs.getincrementaldecoder('utf-8')('replace')

def show(data:bytes):
    text = decoder.decode(data)
    if text:
        sys.stdout.write(text)
        sys.stdout.flush()

actionMap = {
    b"\x1b\x5b\x41": 'rotate_right',
    b"\x1b\x5b\x31\x3b\x32\x41": 'rotate_left',
    b"\x1b\x5b\x42": 'down',
    b"\x1b\x5b\x31\x3b\x32\x42": 'fine_down',
    b"\x1b\x5b\x43": 'right',
    b"\x1b\x5b\x31\x3b\x32\x43": 'fine_right',
    b"\x1b\x5b\x44": 'left',
    b"\x1b\x5b\x31\x3b\x32\x44": 'fine_left',
}

def findAction(data:bytes) -> list[str]:
    actions:list[str] = []
    for key, action in actionMap.items():
        if data.startswith(key):
            actions.append(action)
    return actions

fd = sys.stdin.fileno()
old = termios.tcgetattr(fd)
try:
    tty.setcbreak(fd)
    while True:
        readable, _, _ = select.select([s, fd], [], [])
        if fd in readable:
            data = os.read(fd, 4096)
            if not data:
                break
            sendActions = findAction(data)
            for action in sendActions:
                s.sendall((action + '\n').encode('utf-8'))
        if s in readable:
            chunk = s.recv(4096)
            if not chunk:
                break
            show(chunk)
finally:
    termios.tcsetattr(fd, termios.TCSADRAIN, old)
