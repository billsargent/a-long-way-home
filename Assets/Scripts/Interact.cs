using System.Collections.Generic; using UnityEngine;
/// Lightweight registry of things you can use. No colliders, just "near and looked at".
public static class Interact {
    public class Spot { public Transform root; public Vector3 pos; public string prompt, result, payload; public Quaternion rot; }
    public static readonly List<Spot> All=new();
    public static void Add(Transform root,Vector3 pos,string prompt,string result,Quaternion rot,string payload=null)=>All.Add(new Spot{root=root,pos=pos,prompt=prompt,result=result,rot=rot,payload=payload});
    public static Spot Find(Vector3 eye,Vector3 fwd){ Spot best=null; float bs=.80f; foreach(var s in All){ var d=s.pos-eye; float m=d.sqrMagnitude; if(m>6.8f||!s.root||!s.root.gameObject.activeInHierarchy) continue; float k=Vector3.Dot(d.normalized,fwd); if(m<1.2f) k+=.08f; k-=Mathf.Sqrt(m)*.03f; if(k>bs){ bs=k; best=s; } } return best; }
    public static readonly string[] Passages={
        "THE LAST HARBOR\n\nThe ferry came in with nobody on it, which was not unusual for a Tuesday, except that the kettle in the galley was still warm, and someone had set out two cups.",
        "PAPER LANTERN\n\nMy grandmother kept a drawer of keys that opened nothing. When I asked why, she said a house should always have more keys than doors. It keeps the house curious.",
        "A HISTORY OF SMALL BRIDGES\n\nThe first bridge in the city was eleven paces long and crossed no water at all. It was built, the records say, so that two brothers could stop arguing about whose side of the lane was higher.",
        "THE CROW ATLAS\n\nCrows do not use our maps. Theirs mark which windows open, which gardeners forget their lunch, and the exact hour at which the bakery on the corner throws out its burnt ends.",
        "MIDNIGHT ORCHARD\n\nIf you pick a pear before dawn it will taste of whatever you dreamed. This is why the pickers here sleep badly on purpose, and why the preserves sell so well.",
        "LETTERS TO A LIGHTHOUSE\n\nDear Lighthouse, I have taken the third turning as you advised. The sea is now on the wrong side of everything. Please advise further.",
        "THE QUIET ENGINE\n\nShe built it to do nothing, and it did nothing beautifully. People came from three towns over to watch it not go.",
        "SALT AND SIGNAL\n\nThe radio only ever received one station, and the station only ever played rain. He had left it on for nine years and had not once needed an umbrella indoors." };
}
