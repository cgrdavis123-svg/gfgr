using UnityEngine;

namespace GoneFishing
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        GameDirector game;
        GUIStyle heading, big, regular, tiny, right, button;
        readonly Color ink=new Color(.05f,.09f,.12f,.94f);
        readonly Color cream=new Color(.97f,.95f,.85f);
        readonly Color mint=new Color(.48f,.90f,.71f);
        readonly Color coral=new Color(1f,.39f,.25f);
        readonly Color gold=new Color(1f,.79f,.36f);
        Vector2 journalScroll;

        public void Initialize(GameDirector director) { game=director; }
        void Styles()
        {
            heading=Style(22,FontStyle.Bold,cream,TextAnchor.MiddleLeft);
            big=Style(34,FontStyle.Bold,cream,TextAnchor.MiddleCenter);
            regular=Style(17,FontStyle.Normal,cream,TextAnchor.MiddleLeft);
            tiny=Style(14,FontStyle.Normal,new Color(.78f,.84f,.83f),TextAnchor.MiddleLeft);
            right=Style(17,FontStyle.Bold,cream,TextAnchor.MiddleRight);
            button=new GUIStyle(GUI.skin.button) {fontSize=17,fontStyle=FontStyle.Bold};
        }
        static GUIStyle Style(int size,FontStyle weight,Color color,TextAnchor align)
        {
            return new GUIStyle(GUI.skin.label) {fontSize=size,fontStyle=weight,alignment=align,normal={textColor=color}};
        }
        static void Fill(Rect rect,Color color)
        {
            var old=GUI.color; GUI.color=color; GUI.DrawTexture(rect,Texture2D.whiteTexture); GUI.color=old;
        }
        void Label(Rect rect,string value,GUIStyle style) { GUI.Label(rect,value,style); }
        void Bar(Rect r,float amount,Color color)
        {
            Fill(r,new Color(.20f,.25f,.27f)); Fill(new Rect(r.x,r.y,r.width*Mathf.Clamp01(amount),r.height),color);
        }
        void OnGUI()
        {
            if(game==null||game.Player==null) return;
            Styles();
            // Render at a virtual 1280x720 resolution, preserving proportions at other aspect ratios.
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float ox=(Screen.width-1280*scale)*.5f, oy=(Screen.height-720*scale)*.5f;
            var old=GUI.matrix; GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(game.Mode==GameMode.BossFight&&game.Player.HitFlash>0)
            {
                var red=new Color(.85f,.06f,.08f,game.Player.HitFlash*.15f);
                Fill(new Rect(0,0,1280,720),red);
            }
            Fill(new Rect(26,26,260,100),ink);
            Fill(new Rect(26,26,4,100),game.Mode==GameMode.BossFight?coral:mint);
            Label(new Rect(42,35,230,30),"WILLOWMERE",heading);
            Label(new Rect(42,69,230,24),$"{game.Progress.coins} shells  •  Lv {game.Progress.blasterLevel}",regular);
            Label(new Rect(42,94,230,22),$"Fish {game.Progress.ordinaryCatches}    Bosses {game.Progress.bossWins}",tiny);
            if(game.Mode==GameMode.Fishing) Fishing();
            else if(game.Mode==GameMode.BossFight) Combat();
            if(!string.IsNullOrEmpty(game.Notice)&&!game.Paused&&!game.JournalOpen)
            {
                Fill(new Rect(300,122,680,43),ink);
                Label(new Rect(310,122,660,43),game.Notice,Style(17,FontStyle.Bold,cream,TextAnchor.MiddleCenter));
            }
            if(game.Mode==GameMode.Victory||game.Mode==GameMode.Defeat) Result();
            if(game.JournalOpen) Journal();
            if(game.Paused) Pause();
            GUI.matrix=old;
        }
        void Fishing()
        {
            var f=game.Fishing;
            Crosshair(mint);
            Fill(new Rect(26,650,1228,44),ink);
            Label(new Rect(43,650,1196,44),"WASD Move   •   Mouse Look   •   LMB Fish   •   RMB Cancel   •   U Upgrade   •   J Journal   •   Esc Pause",regular);
            Fill(new Rect(390,510,500,116),ink);
            string msg;
            switch(f.Stage)
            {
                case FishingStage.Waiting: msg="Waiting for a bite…"; break;
                case FishingStage.Bite: msg="BITE! CLICK NOW"; Bar(new Rect(412,574,456,12),f.BiteRemaining,gold); break;
                case FishingStage.Reeling:
                    msg="REEL IT IN";
                    Label(new Rect(412,546,100,20),"Catch",tiny); Bar(new Rect(510,552,358,12),f.ReelProgress,mint);
                    Label(new Rect(412,568,100,20),"Tension",tiny); Bar(new Rect(510,574,358,12),f.Tension,f.Tension>.72f?coral:gold);
                    Label(new Rect(412,595,456,23),"Hold to reel. Release before the tension maxes out.",tiny);
                    break;
                default:
                    msg=f.NearWater?"Cast your line":"Walk out onto the fishing dock";
                    Label(new Rect(412,568,456,22),f.NearWater?"Left click to cast into the lake.":"Head toward the water to find a fishing spot.",tiny);
                    break;
            }
            Label(new Rect(412,516,456,30),msg,heading);
            Label(new Rect(1030,630,220,21),$"Upgrade: {game.Progress.UpgradeCost} shells",right);
        }
        void Crosshair(Color color)
        {
            Fill(new Rect(635,359,10,2),color); Fill(new Rect(639,355,2,10),color);
        }
        void Combat()
        {
            var p=game.Player; var b=game.Boss;
            Crosshair(Color.white);
            if(b)
            {
                Fill(new Rect(325,26,630,83),ink);
                Label(new Rect(340,33,600,31),b.BossName,Style(23,FontStyle.Bold,cream,TextAnchor.MiddleCenter));
                Bar(new Rect(346,69,588,13),b.Health/b.MaxHealth,coral);
                Label(new Rect(346,83,588,19),$"PHASE {b.Phase}  •  {Mathf.CeilToInt(b.Health)} / {Mathf.CeilToInt(b.MaxHealth)} HP",Style(13,FontStyle.Bold,cream,TextAnchor.MiddleCenter));
                if(!string.IsNullOrEmpty(b.Telegraph))
                {
                    Fill(new Rect(420,182,440,40),new Color(.43f,.10f,.10f,.92f));
                    Label(new Rect(426,182,428,40),b.Telegraph,Style(17,FontStyle.Bold,cream,TextAnchor.MiddleCenter));
                }
            }
            Fill(new Rect(26,570,310,124),ink);
            Label(new Rect(42,581,278,25),$"HEALTH   {Mathf.CeilToInt(p.Health)} / 100",heading);
            Bar(new Rect(42,617,278,15),p.Health/100,mint);
            Label(new Rect(42,640,90,22),"DASH",tiny); Bar(new Rect(112,646,208,10),p.DashReady,gold);
            Label(new Rect(42,662,278,22),"Shift to dodge • brief invulnerability",tiny);
            Fill(new Rect(960,570,294,124),ink);
            Label(new Rect(976,580,262,35),p.Reloading?"RELOADING…":$"{p.Ammo} / 8  DARTS",heading);
            Label(new Rect(976,624,262,23),"LMB Fire   •   R Reload",regular);
            Label(new Rect(976,654,262,23),"Aim at the fish. Keep moving.",tiny);
        }
        void Result()
        {
            Fill(new Rect(0,0,1280,720),new Color(.02f,.04f,.06f,.76f));
            Fill(new Rect(350,194,580,328),ink);
            Fill(new Rect(350,194,580,5),game.Mode==GameMode.Victory?mint:coral);
            Label(new Rect(372,223,536,56),game.ResultTitle,big);
            var center=Style(20,FontStyle.Normal,cream,TextAnchor.MiddleCenter); center.wordWrap=true;
            Label(new Rect(380,294,520,102),game.ResultText,center);
            if(GUI.Button(new Rect(460,430,360,54),"Return to fishing  [Enter]",button)) game.ReturnToFishing();
        }
        void Journal()
        {
            Fill(new Rect(0,0,1280,720),new Color(.02f,.04f,.06f,.8f));
            Fill(new Rect(280,115,720,490),ink);
            Label(new Rect(310,135,660,45),"THE CATCH JOURNAL",heading);
            var fish=game.Config.fish;
            if(fish==null) fish=System.Array.Empty<FishDefinition>();
            journalScroll=GUI.BeginScrollView(new Rect(310,193,660,323),journalScroll,new Rect(0,0,640,Mathf.Max(323,fish.Length*53)));
            for(int i=0;i<fish.Length;i++)
            {
                if(fish[i]==null) continue;
                bool known=System.Array.IndexOf(game.Progress.journal,fish[i].name)>=0;
                string name=known?fish[i].name:"Undiscovered species";
                Fill(new Rect(0,i*53,640,46),new Color(.12f,.18f,.20f));
                Label(new Rect(12,i*53,460,46),name,regular);
                Label(new Rect(470,i*53,150,46),known?fish[i].rarity.ToString():"???",right);
            }
            GUI.EndScrollView();
            if(GUI.Button(new Rect(540,535,200,45),"Close [J]",button)) game.CloseJournal();
        }
        void Pause()
        {
            Fill(new Rect(0,0,1280,720),new Color(.02f,.04f,.06f,.76f));
            Fill(new Rect(430,220,420,280),ink);
            Label(new Rect(450,238,380,55),"PAUSED",big);
            if(GUI.Button(new Rect(490,320,300,50),"Resume [Esc]",button)) game.SetPause(false);
            if(GUI.Button(new Rect(490,390,300,50),"Quit game",button))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
