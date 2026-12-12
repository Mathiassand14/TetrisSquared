.PHONY: compile run

install: 
	dotnet new install "OpenMaui.Linux.Templates@10.0.*"

compile:
	dotnet build TetrisSquared.sln
	rm -rf bin
	mkdir -p bin/extensions/default bin/maui
	rsync -a TetrisSquared/bin/Debug/net10.0/ bin/
	rsync -a DLL_Extensions/bin/Debug/net10.0/ bin/extensions/default/
	rsync -a OpenMaui/bin/Debug/net10.0/ bin/maui/

run: compile
	dotnet bin/TetrisSquared.dll
