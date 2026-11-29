
VcClientSampps.dll: dlldata.obj VcClientSamp_p.obj VcClientSamp_i.obj
	link /dll /out:VcClientSampps.dll /def:VcClientSampps.def /entry:DllMain dlldata.obj VcClientSamp_p.obj VcClientSamp_i.obj \
		kernel32.lib rpcndr.lib rpcns4.lib rpcrt4.lib oleaut32.lib uuid.lib \
.c.obj:
	cl /c /Ox /DWIN32 /D_WIN32_WINNT=0x0400 /DREGISTER_PROXY_DLL \
		$<

clean:
	@del VcClientSampps.dll
	@del VcClientSampps.lib
	@del VcClientSampps.exp
	@del dlldata.obj
	@del VcClientSamp_p.obj
	@del VcClientSamp_i.obj
