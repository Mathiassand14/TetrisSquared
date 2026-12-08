import codecs, os, socket, sys, threading
s = socket.create_connection(('127.0.0.1', int(sys.argv[1])))
decoder = codecs.getincrementaldecoder('utf-8')('replace')
def show(data):
    text = decoder.decode(data)
    if text:
        sys.stdout.write(text)
        sys.stdout.flush()
if os.name == 'nt':
    import msvcrt
    special = {'H': b'\x1b[A', 'P': b'\x1b[B', 'M': b'\x1b[C', 'K': b'\x1b[D', 'G': b'\x1b[H', 'O': b'\x1b[F', 'I': b'\x1b[5~', 'Q': b'\x1b[6~', 'R': b'\x1b[2~', 'S': b'\x1b[3~'}
    def send_keys():
        while True:
            key = msvcrt.getwch()
            if key in ('\x00', '\xe0'):
                data = special.get(msvcrt.getwch())
                if data is not None:
                    s.sendall(data)
            elif key == '\r':
                s.sendall(b'\n')
            else:
                s.sendall(key.encode('utf-8', errors='replace'))
    threading.Thread(target=send_keys, daemon=True).start()
    while True:
        chunk = s.recv(4096)
        if not chunk:
            break
        show(chunk)
else:
    import os, select, termios, tty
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
                data = data.replace(b'\r\n', b'\n').replace(b'\r', b'\n')
                s.sendall(data)
            if s in readable:
                chunk = s.recv(4096)
                if not chunk:
                    break
                show(chunk)
    finally:
        termios.tcsetattr(fd, termios.TCSADRAIN, old)
