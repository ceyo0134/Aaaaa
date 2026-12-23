# AssetRipper bos (sahte) shader cikariyor; TextMeshPro'nun gerceklerini Unity'den indirip yerine koyar.
import io, os, re, tarfile, urllib.request

URL = "https://download.packages.unity.com/com.unity.textmeshpro/-/com.unity.textmeshpro-3.0.6.tgz"
DESTS = ["Assets/Resources/shaders", "Assets/Shader"]

def read(url):
    return urllib.request.urlopen(url, timeout=120).read()

pkg = tarfile.open(fileobj=io.BytesIO(read(URL)), mode="r:gz")
member = next(m for m in pkg.getmembers() if m.name.endswith("TMP Essential Resources.unitypackage"))
res = tarfile.open(fileobj=io.BytesIO(pkg.extractfile(member).read()), mode="r:gz")
files = {m.name.lstrip("./"): m for m in res.getmembers() if m.isfile()}

shaders, includes = {}, {}
for name, m in files.items():
    if not name.endswith("/pathname"):
        continue
    path = res.extractfile(m).read().decode().splitlines()[0]
    asset = name[:-len("pathname")] + "asset"
    if asset not in files:
        continue
    data = res.extractfile(files[asset]).read()
    if path.endswith(".shader"):
        shaders[re.search(rb'Shader\s+"([^"]+)"', data).group(1)] = data
    elif path.endswith((".cginc", ".hlsl")):
        includes[os.path.basename(path)] = data

done = 0
for DEST in DESTS:
    for f in os.listdir(DEST):
        if f.endswith(".shader"):
            p = os.path.join(DEST, f)
            name = re.search(rb'Shader\s+"([^"]+)"', open(p, "rb").read()).group(1)
            if name in shaders:
                open(p, "wb").write(shaders[name])
                done += 1
            else:
                print("eslesmedi:", name)
    for f, data in includes.items():
        open(os.path.join(DEST, f), "wb").write(data)
print("degisen shader:", done, "include:", sorted(includes))
if not done:
    raise SystemExit("hic shader degismedi")
