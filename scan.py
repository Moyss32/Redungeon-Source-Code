import re,sys
for m in open('work/il.txt',encoding='utf8').read().split('## ')[1:]:
 n=m.split(' ')[0].split('.')[-1] if '::.ctor' not in m.split(' ')[0] else m.split(' ')[0].split('States.')[-1]
 if not re.search(sys.argv[1],m.split(' ')[0]):continue
 print(m.split(' ')[0])
 lines=m.splitlines()[1:]
 for i,l in enumerate(lines):
  if not l.startswith("IL_"):continue
  if len(sys.argv)>2 and not re.search(sys.argv[2],l):continue
  if len(sys.argv)>3 and not int(sys.argv[3],16)<=int(l[3:7],16)<=int(sys.argv[4],16):continue
  s=re.sub('Microsoft.Xna.Framework.|Knighter.|System.|Graphics.|States.|Helpers.|Gameplay.', '',l)
  if '::get_Item(T)' in l:s+=' '+lines[i-1][9:]
  print(s.replace('IL_','').split('(')[0][:105])

