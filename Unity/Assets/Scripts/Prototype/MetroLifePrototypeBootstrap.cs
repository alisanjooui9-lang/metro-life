using System.Collections.Generic;
using UnityEngine;

namespace MetroLife.Prototype
{
    /// <summary>
    /// Offline vertical-slice prototype. Generates a small city, player, vehicle,
    /// camera and touch-friendly HUD at runtime. This is not the online release.
    /// </summary>
    public sealed class MetroLifePrototypeBootstrap : MonoBehaviour
    {
        private CharacterController player;
        private Transform playerVisual;
        private Camera gameCamera;
        private Rigidbody vehicleBody;
        private Transform vehicleRoot;
        private bool driving;
        private bool phoneOpen;
        private bool jobActive;
        private string activeJob = "";
        private int coin;
        private int selectedPhoneTab;
        private float verticalVelocity;
        private float speed;
        private string notice = "به METRO LIFE خوش آمدی";
        private float noticeUntil;
        private readonly List<GameObject> generated = new List<GameObject>();

        private const float WalkSpeed = 5.2f;
        private const float Gravity = -22f;

        private void Start()
        {
            Application.targetFrameRate = 60;
            coin = PlayerPrefs.GetInt("METROLIFE_DEMO_COIN", 250);
            BuildWorld();
            BuildPlayer();
            BuildVehicle();
            BuildCamera();
            Say("شهر آزمایشی آماده است · نسخه آفلاین");
        }

        private void Update()
        {
            if (player == null) return;
            if (Input.GetKeyDown(KeyCode.Escape)) phoneOpen = !phoneOpen;
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F))
                Interact();

            if (!phoneOpen)
            {
                if (driving) DriveVehicle();
                else MovePlayer();
            }
            FollowCamera();
        }

        private void BuildWorld()
        {
            RenderSettings.ambientLight = new Color(.58f, .62f, .68f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.66f, .72f, .78f);
            RenderSettings.fogDensity = .008f;
            var lightObject = new GameObject("METRO LIFE · Sun");
            generated.Add(lightObject);
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            MakeCube("City ground", new Vector3(0,-.6f,0), new Vector3(180,1,180), new Color(.24f,.34f,.28f));
            MakeCube("Main avenue", new Vector3(0,-.04f,0), new Vector3(13,.12f,150), new Color(.12f,.14f,.17f));
            MakeCube("Cross street", new Vector3(0,-.03f,0), new Vector3(150,.12f,12), new Color(.12f,.14f,.17f));
            MakeCube("Sidewalk west", new Vector3(-8,-.01f,0), new Vector3(2,.18f,150), new Color(.48f,.49f,.48f));
            MakeCube("Sidewalk east", new Vector3(8,-.01f,0), new Vector3(2,.18f,150), new Color(.48f,.49f,.48f));
            for (int i=0;i<13;i++)
            {
                float z = -60 + i*10;
                MakeCube("Road marking", new Vector3(0,.04f,z), new Vector3(.22f,.025f,4.2f), new Color(.9f,.84f,.55f));
            }

            var palette = new[] {
                new Color(.72f,.76f,.81f), new Color(.78f,.68f,.57f),
                new Color(.54f,.67f,.72f), new Color(.76f,.73f,.64f),
                new Color(.62f,.68f,.60f)
            };
            for (int side=-1; side<=1; side+=2)
            for (int i=0;i<7;i++)
            {
                float z=-48+i*16;
                float x=side*(19f+(i%2)*5f);
                float h=Random.Range(9f,19f);
                var building=MakeCube("District building",new Vector3(x,h*.5f,z),
                    new Vector3(Random.Range(11f,16f),h,Random.Range(10f,14f)),palette[i%palette.Length]);
                for(int floor=1;floor<Mathf.FloorToInt(h/3.2f);floor++)
                {
                    float y=floor*3.1f;
                    for(int w=-1;w<=1;w++)
                    {
                        var window=MakeCube("Window",new Vector3(x+w*3.1f,y,z-7.06f*(side>0?1:-1)),
                            new Vector3(1.65f,1.25f,.08f),new Color(.15f,.32f,.43f));
                        window.transform.SetParent(building.transform,true);
                    }
                }
            }

            MakeCube("METRO MARKET",new Vector3(-24,1.8f,3),new Vector3(13,3.6f,10),new Color(.12f,.32f,.29f));
            MakeCube("GARAGE",new Vector3(25,2.2f,-20),new Vector3(14,4.4f,13),new Color(.22f,.25f,.31f));
            MakeCube("BUS DEPOT",new Vector3(-27,2f,-28),new Vector3(15,4f,12),new Color(.35f,.29f,.2f));
            for(int i=0;i<16;i++)
            {
                float z=-60+i*8;
                MakeLamp(new Vector3(-10,0,z));
                MakeLamp(new Vector3(10,0,z));
            }
        }

        private void BuildPlayer()
        {
            var root=new GameObject("Player · Prototype");
            generated.Add(root);
            player=root.AddComponent<CharacterController>();
            player.height=1.85f;
            player.radius=.36f;
            player.center=new Vector3(0,.93f,0);
            root.transform.position=new Vector3(2,0,-5);

            playerVisual=GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            playerVisual.name="Clay character";
            playerVisual.SetParent(root.transform,false);
            playerVisual.localPosition=new Vector3(0,0,0);
            playerVisual.localScale=new Vector3(.72f,1f,.72f);
            SetColor(playerVisual.gameObject,new Color(.79f,.56f,.39f));
            var head=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name="Character head"; head.transform.SetParent(root.transform,false);
            head.transform.localPosition=new Vector3(0,1.12f,0);
            head.transform.localScale=Vector3.one*.48f;
            SetColor(head,new Color(.9f,.69f,.51f));
            Destroy(head.GetComponent<Collider>());
            Destroy(playerVisual.GetComponent<Collider>());
        }

        private void BuildVehicle()
        {
            vehicleRoot=new GameObject("METRO Sedan · Original prototype");
            generated.Add(vehicleRoot);
            vehicleRoot.transform.position=new Vector3(4,0,-1);
            var body=GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name="Sedan body"; body.transform.SetParent(vehicleRoot.transform,false);
            body.transform.localPosition=new Vector3(0,.72f,0);
            body.transform.localScale=new Vector3(2.05f,.72f,4.1f);
            SetColor(body,new Color(.08f,.32f,.43f));
            var cabin=GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name="Glass cabin"; cabin.transform.SetParent(vehicleRoot.transform,false);
            cabin.transform.localPosition=new Vector3(0,1.35f,-.12f);
            cabin.transform.localScale=new Vector3(1.65f,.68f,1.95f);
            SetColor(cabin,new Color(.12f,.22f,.28f));
            Destroy(cabin.GetComponent<Collider>());
            for(int x=-1;x<=1;x+=2)
            for(int z=-1;z<=1;z+=2)
            {
                var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name="Wheel"; wheel.transform.SetParent(vehicleRoot.transform,false);
                wheel.transform.localPosition=new Vector3(x*1.02f,.42f,z*1.32f);
                wheel.transform.localRotation=Quaternion.Euler(0,0,90);
                wheel.transform.localScale=new Vector3(.38f,.18f,.38f);
                SetColor(wheel,new Color(.035f,.04f,.05f));
                Destroy(wheel.GetComponent<Collider>());
            }
            vehicleBody=vehicleRoot.AddComponent<Rigidbody>();
            vehicleBody.mass=1250f; vehicleBody.drag=.65f; vehicleBody.angularDrag=2.5f;
            vehicleBody.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
            var collider=vehicleRoot.AddComponent<BoxCollider>();
            collider.center=new Vector3(0,.8f,0);
            collider.size=new Vector3(2.05f,1.35f,4.1f);
        }

        private void BuildCamera()
        {
            var cameraObject=new GameObject("METRO LIFE · Third Person Camera");
            generated.Add(cameraObject);
            gameCamera=cameraObject.AddComponent<Camera>();
            gameCamera.fieldOfView=64f;
            cameraObject.AddComponent<AudioListener>();
            FollowCamera();
        }

        private void MovePlayer()
        {
            float h=Mathf.Clamp(Input.GetAxisRaw("Horizontal")+touchHorizontal,-1f,1f);
            float v=Mathf.Clamp(Input.GetAxisRaw("Vertical")+touchVertical,-1f,1f);
            Vector3 input=new Vector3(h,0,v);
            if(input.sqrMagnitude>1) input.Normalize();
            Vector3 forward=Vector3.ProjectOnPlane(gameCamera.transform.forward,Vector3.up).normalized;
            Vector3 right=Vector3.ProjectOnPlane(gameCamera.transform.right,Vector3.up).normalized;
            Vector3 move=forward*input.z+right*input.x;
            if(player.isGrounded && verticalVelocity<0) verticalVelocity=-2f;
            verticalVelocity+=Gravity*Time.deltaTime;
            player.Move((move*WalkSpeed+Vector3.up*verticalVelocity)*Time.deltaTime);
            if(move.sqrMagnitude>.01f)
                player.transform.rotation=Quaternion.Slerp(player.transform.rotation,Quaternion.LookRotation(move),12f*Time.deltaTime);
        }

        private void DriveVehicle()
        {
            float throttle=Mathf.Clamp(Input.GetAxisRaw("Vertical")+touchVertical,-1f,1f);
            float steer=Mathf.Clamp(Input.GetAxisRaw("Horizontal")+touchHorizontal,-1f,1f);
            vehicleBody.AddForce(vehicleRoot.transform.forward*throttle*7800f,ForceMode.Force);
            float turn=Mathf.Clamp(vehicleBody.velocity.magnitude/5f,0,1);
            vehicleRoot.transform.Rotate(0,steer*75f*turn*Time.deltaTime,0);
            vehicleBody.velocity=Vector3.ClampMagnitude(vehicleBody.velocity,25f);
            speed=vehicleRoot.InverseTransformDirection(vehicleBody.velocity).z*3.6f;
            if(Input.GetKeyDown(KeyCode.Space)) vehicleBody.velocity*=.92f;
        }

        private void Interact()
        {
            if(driving)
            {
                driving=false;
                player.enabled=false;
                player.transform.position=vehicleRoot.position+vehicleRoot.right*2.4f+Vector3.up*.2f;
                player.enabled=true;
                playerVisual.gameObject.SetActive(true);
                Say("از خودرو پیاده شدی");
                return;
            }
            if(Vector3.Distance(player.transform.position,vehicleRoot.position)<5f)
            {
                driving=true;
                playerVisual.gameObject.SetActive(false);
                vehicleBody.velocity=Vector3.zero;
                Say("سوار خودرو شدی");
            }
            else Say("برای سوار شدن به خودرو نزدیک شو");
        }

        private void FollowCamera()
        {
            if(gameCamera==null) return;
            Transform target=driving?vehicleRoot:player.transform;
            Vector3 focus=target.position+Vector3.up*(driving?1.4f:1.25f);
            Vector3 desired=focus-target.forward*(driving?8f:6f)+Vector3.up*(driving?4f:3.1f);
            gameCamera.transform.position=Vector3.Lerp(gameCamera.transform.position,desired,8f*Time.deltaTime);
            gameCamera.transform.LookAt(focus);
        }

        private void MakeLamp(Vector3 p)
        {
            var pole=MakeCube("Street light pole",p+Vector3.up*2.1f,new Vector3(.12f,4.2f,.12f),new Color(.2f,.22f,.24f));
            MakeCube("Street light",p+new Vector3(.55f,4.1f,0),new Vector3(1.1f,.15f,.35f),new Color(.92f,.83f,.58f));
        }

        private GameObject MakeCube(string name,Vector3 position,Vector3 scale,Color color)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=name; obj.transform.position=position; obj.transform.localScale=scale;
            SetColor(obj,color); generated.Add(obj); return obj;
        }

        private static void SetColor(GameObject obj,Color color)
        {
            var renderer=obj.GetComponent<Renderer>();
            if(renderer!=null)
            {
                var material=new Material(Shader.Find("Standard"));
                material.color=color; renderer.material=material;
            }
        }

        private void OnGUI()
        {
            touchHorizontal=0f;
            touchVertical=0f;
            float scale=Mathf.Clamp(Screen.width/900f,.72f,1.25f);
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float w=Screen.width/scale, h=Screen.height/scale;
            GUI.skin.button.fontSize=18; GUI.skin.label.fontSize=17; GUI.skin.box.fontSize=17;
            GUI.color=new Color(.055f,.075f,.09f,.94f);
            GUI.Box(new Rect(18,16,300,88),"");
            GUI.color=Color.white;
            GUI.Label(new Rect(34,23,270,28),"METRO LIFE  /  CITY ROLEPLAY");
            GUI.Label(new Rect(34,55,270,30),"COIN  "+coin+"     "+(driving?"VEHICLE":"ON FOOT"));

            GUI.color=new Color(.04f,.08f,.1f,.9f);
            GUI.Box(new Rect(w-210,16,190,72),"");
            GUI.color=Color.white;
            GUI.Label(new Rect(w-195,24,165,26),"OFFLINE PROTOTYPE");
            GUI.Label(new Rect(w-195,52,165,24),"Build 0.1 · City Block");

            if(!phoneOpen)
            {
                float bx=34, by=h-165;
                GUI.color=new Color(.12f,.18f,.21f,.9f);
                GUI.Box(new Rect(bx-12,by-12,190,145),"");
                GUI.color=Color.white;
                if(GUI.RepeatButton(new Rect(bx,by,55,55),"◀")) InputAxis("Horizontal",-1);
                if(GUI.RepeatButton(new Rect(bx+112,by,55,55),"▶")) InputAxis("Horizontal",1);
                if(GUI.RepeatButton(new Rect(bx+56,by-52,55,48),"▲")) InputAxis("Vertical",1);
                if(GUI.RepeatButton(new Rect(bx+56,by+52,55,48),"▼")) InputAxis("Vertical",-1);
                GUI.color=new Color(.08f,.25f,.3f,.96f);
                if(GUI.Button(new Rect(w-155,h-105,125,65),driving?"پیاده شو":"سوار شو")) Interact();
                if(GUI.Button(new Rect(w-155,105,125,55),"گوشی")) phoneOpen=true;
                if(GUI.Button(new Rect(w-155,170,125,48),"شغل‌ها")) {phoneOpen=true;selectedPhoneTab=0;}
            }
            else DrawPhone(w,h);

            if(Time.time<noticeUntil)
            {
                GUI.color=new Color(.04f,.08f,.1f,.92f);
                GUI.Box(new Rect(w*.5f-210, h-85,420,48),"");
                GUI.color=Color.white;
                GUI.Label(new Rect(w*.5f-195,h-77,390,32),notice);
            }
            GUI.matrix=Matrix4x4.identity;
        }

        private float touchHorizontal, touchVertical;
        private void InputAxis(string axis,float value)
        {
            if(axis=="Horizontal") touchHorizontal=value; else touchVertical=value;
        }

        private void DrawPhone(float w,float h)
        {
            GUI.color=new Color(.025f,.045f,.06f,.98f);
            GUI.Box(new Rect(w*.5f-230,65,460,h-130),"");
            GUI.color=Color.white;
            GUI.Label(new Rect(w*.5f-205,82,400,36),"METRO PHONE  ·  CITY SERVICES");
            string[] tabs={"Jobs","Garage","Bank","Map"};
            for(int i=0;i<tabs.Length;i++)
            {
                if(GUI.Button(new Rect(w*.5f-205+i*103,130,98,42),tabs[i])) selectedPhoneTab=i;
            }
            Rect content=new Rect(w*.5f-205,190,410,h-330);
            GUI.color=new Color(.08f,.12f,.15f,.96f); GUI.Box(content,""); GUI.color=Color.white;
            if(selectedPhoneTab==0)
            {
                GUI.Label(new Rect(content.x+18,content.y+16,370,35),"Choose a city occupation");
                string[] jobs={"Taxi Driver","Delivery Courier","Mechanic","Bus Driver","Shop Worker"};
                for(int i=0;i<jobs.Length;i++)
                    if(GUI.Button(new Rect(content.x+18,content.y+55+i*48,370,40),jobs[i])) {activeJob=jobs[i];jobActive=true;Say("شغل انتخاب شد: "+activeJob);}
                if(jobActive && GUI.Button(new Rect(content.x+18,content.y+310,370,42),"Complete demo shift  +50 COIN"))
                {coin+=50;PlayerPrefs.SetInt("METROLIFE_DEMO_COIN",coin);jobActive=false;Say("پاداش آزمایشی ثبت شد");}
            }
            else if(selectedPhoneTab==1)
            {
                GUI.Label(new Rect(content.x+18,content.y+18,370,40),"Personal Garage");
                GUI.Label(new Rect(content.x+18,content.y+70,370,90),"Original METRO Sedan\nStatus: Prototype vehicle\nDrive near the car and tap Enter.");
            }
            else if(selectedPhoneTab==2)
            {
                GUI.Label(new Rect(content.x+18,content.y+18,370,40),"City Bank · Demo Wallet");
                GUI.Label(new Rect(content.x+18,content.y+70,370,50),"COIN: "+coin);
                GUI.Label(new Rect(content.x+18,content.y+115,370,70),"GEM: 0\nDemo balances are stored locally only.");
            }
            else
            {
                GUI.Label(new Rect(content.x+18,content.y+18,370,35),"District map");
                GUI.Label(new Rect(content.x+18,content.y+65,370,160),"CENTRAL AVENUE\nMETRO MARKET\nCITY GARAGE\nBUS DEPOT\nRESIDENTIAL BLOCK");
            }
            GUI.color=new Color(.08f,.25f,.3f,.96f);
            if(GUI.Button(new Rect(w*.5f-85,h-118,170,48),"Close phone")) phoneOpen=false;
            GUI.color=Color.white;
        }

        private void Say(string value) { notice=value; noticeUntil=Time.time+3.5f; }

        private void OnDestroy()
        {
            // Generated objects are owned by this scene. Unity releases them on scene unload.
        }
    }
}