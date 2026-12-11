[TOC]

----

# Housekeeping

## Unity, quick reminder of QWERTY tools:

| Command | Tool/Mode | Description |
| :--- | :--- | :--- |
| **Q** | Hand | For panning and navigating the Scene view. |
| **W** | Move | For translating (moving) objects along their X, Y, and Z axes. |
| **E** | Rotate | For rotating objects around their local or global axes. |
| **R** | Scale | For uniformly or non-uniformly scaling (stretching/resizing) objects. |
| **T** | Rect Transform | Primarily used for UI elements and 2D objects. |
| **Y** | Transform | A combination of the Move, Rotate, and Scale tools in a single gizmo. |

## Build Notes
- I am using 6000.6.12f1
- Universal Render 2D Pipeline is active
- In my notes, I  refer to panels as:

| &nbsp; Panel Name &nbsp; | &nbsp; Short Form &nbsp; | &nbsp; Description &nbsp; |
| :--- | :--- | :--- |
| &nbsp; Scene | &nbsp; **S** | &nbsp; Where you can drag objects and build 3D scene |
| &nbsp; Hierarchy | &nbsp; **H** | &nbsp;  See objects and their inheritance |
| &nbsp; Inspector | &nbsp; **I** | &nbsp; Detailed information on components for selected object &nbsp;|
| &nbsp; Project | &nbsp; **P** | &nbsp;  See resources relative to file directory |
| &nbsp; Game | &nbsp; **G** | &nbsp; Where the game is played |



# Resources
- [YouTube Video](https://www.youtube.com/watch?v=8qciEnDt-n8)
- note: this is an old video (2020.3) so we will deviate a bit
- as always, support the original author's work!




# Crteate Project
- 2D, name it DonkeyKong
- Close the Welcome Popup
- delete A, Welcome
- curse unity for adding unnecessary crap
- G; set to 4:3 (1440x1080) mode (standard for old time video games)

# "Get" Sprites 
- note: the author from the resource video gives verbal permission for this
- (at 2:00 minute mark)
- this time we will use sparse checkout to just grab the folder we need
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\temp> git clone -n --depth=1 --filter=tree:0 https://github.com/zigurous/unity-donkey-kong-tutorial
Cloning into 'unity-donkey-kong-tutorial'...
remote: Enumerating objects: 1, done.
remote: Counting objects: 100% (1/1), done.
remote: Total 1 (delta 0), reused 1 (delta 0), pack-reused 0 (from 0)
Receiving objects: 100% (1/1), done.
PS C:\Users\steve\temp> cd .\unity-donkey-kong-tutorial\
PS C:\Users\steve\temp\unity-donkey-kong-tutorial> git sparse-checkout set --no-cone /Assets/Sprites
PS C:\Users\steve\temp\unity-donkey-kong-tutorial> git checkout
remote: Enumerating objects: 9, done.
remote: Counting objects: 100% (9/9), done.
remote: Compressing objects: 100% (9/9), done.
remote: Total 9 (delta 0), reused 5 (delta 0), pack-reused 0 (from 0)
Receiving objects: 100% (9/9), 2.65 KiB | 2.65 MiB/s, done.
remote: Enumerating objects: 18, done.
remote: Counting objects: 100% (18/18), done.
remote: Compressing objects: 100% (5/5), done.
remote: Total 18 (delta 13), reused 18 (delta 13), pack-reused 0 (from 0)
Receiving objects: 100% (18/18), 5.36 KiB | 5.36 MiB/s, done.
Resolving deltas: 100% (13/13), done.
Your branch is up to date with 'origin/main'.
PS C:\Users\steve\temp\unity-donkey-kong-tutorial>
</pre>
- A; create folder; name Sprites
- copy sprites
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
copy: C:\Users\steve\temp\unity-donkey-kong-tutorial\Assets\Sprites
into: A; Sprites
</pre>

# Fix Sprites
- select all A, Sprites
    - Pixels Per Unit: 16
    - Mesh Type: Full Rect
    - Filter Mode: Point (no filter)
    - Compression: None
    - Max Size: 128
    - [Apply]
- select A, Ladder, Platform
    - Wrap Mode: Repeat
    - [Apply]

# Pause, Git
- stop for a second and init git
- select folder, copy a gitignore
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve> set-location .\unity_projects\DonkeyKong\
PS C:\Users\steve\unity_projects\DonkeyKong> copy ..\Unity_Asteroids\.gitignore .
</pre>
- remove more unity pregenerated crap
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\DonkeyKong> del .\Unity.2D.Welcome.csproj
PS C:\Users\steve\unity_projects\DonkeyKong> del .\DonkeyKong.slnx
</pre>
- I shudder to think what other shit is hiding in this awful ... nevermind.
- init
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\DonkeyKong> git init
Initialized empty Git repository in C:/Users/steve/unity_projects/DonkeyKong/.git/
</pre>
- add files
- (ignore the LF CRLF crap. Windows uses two bytes instead of one Unix does)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\DonkeyKong> git add .
warning: in the working copy of '.gitignore', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of '.vsconfig', LF will be replaced by CRLF the next time Git touches it
...
</pre>
- make commit
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\DonkeyKong> git commit -m "setup project; add and configure sprites"
[master (root-commit) 86d4d4b] setup project; add and configure sprites
 70 files changed, 7818 insertions(+)
 create mode 100644 .gitignore
 create mode 100644 .vsconfig
...
</pre>
- command to display pretty log
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
git log --pretty=format:"%C(yellow)%h%Creset - %s %C(green)(%an, %ar)%Creset" --graph
</pre>
- eg:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
PS C:\Users\steve\unity_projects\DonkeyKong> git log --pretty=format:"%C(yellow)%h%Creset - %s %C(green)(%an, %ar)%Creset" --graph
* 86d4d4b - setup project; add and configure sprites (Steve , 6 minutes ago)
PS C:\Users\steve\unity_projects\DonkeyKong>
</pre>


# Create Prefabs for the game
- A: create folder; name Prefabs
- drag A,Sprites,Barrel into Scene; name Barrel
    - add comp: Rigid Body 2D   
    - add comp: Circle Collider 2D
- drag H, Barrel into A, Prefabs
- delete H, Barrel
- drag A, Sprites, DonkeyKong into Scene; name Barrel
    - add comp: Box Collider 2D
- drag H, DonkeyKong into A, Prefabs
- delete H, DonkeyKong
- drag A, Sprites, Ladder into Scene; name Ladder
    - add comp: Box Collider 2D
    - Is Trigger [x]
    - Draw Mode: Tiled
    - (so now we can set a height for the ladder, and it will repeat the sprite)
    - Height: 1
    - Size, Y: 1  (in collider)
    - Color: 00F2F2 (Cyan)
- drag H, Ladder into A, Prefabs
- delete H, Ladder
- drag A, Sprites, Platform into Scene; name Platform
    - add comp: Box Collider 2D
    - Draw Mode: Tiled
    - Color: F3005D (Rosey Pink?)
- drag H, Platform into A, Prefabs
- delete H, Platform
- drag A,Sprites,Mario_Run1 into Scene; name Mario
    - add comp: Rigid Body 2D
    - add comp: Capsule Collider 2D
        - Size, X: 0.65
    - Tag: Player
- drag H, Mario into A, Prefabs
- delete H, Mario
- drag A,Sprites,Princess into Scene; name Princess
    - add comp: Capsule Collider 2D
        - Size, X: 0.65
- drag H, Princess into A, Prefabs
- delete H, Princess
- sidenote:  the name of the Princess is Polline.  
- this is after the American warehouse manager's wife Polly
- (yah, the Japansese mistaked the name. Its ok. It beat Lady.)
- thats it (for now) for prefabs
- git break
- sidenote: if you make seplling mistakes when committing, you can fix
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
git commit --amend -m "Build initial prefabs"
</pre>
- (thats a very useful thing for me to know)

# Building levels

https://youtu.be/8qciEnDt-n8?t=732

- rename A, Scenes, Sample Scene to Level 1
- H, Main Camera
    - Background: Black
    - Size: 7.5
- drag A,Prefab,Platform onto H
    - Position: 0 -6 0
    - Rotation: 0 180 -2 (so platform is tilted, and rotate the RED to point left)
    - Size: 13 0.5 (renderer)
    - Size: 13 (collider)
- not sure how to type this next part; I'll post an image
- keep in mind, for ladders and platforms, you need colldier to match 
- so when you add renderer size, add collider size
- you will also need to add kong, polly and mario
- the red arrow needs to point in the direction the barrel goes
- eg; platform goes from left to right; 0 0 -2
- and platform goes from right to left; 0 180 2
- we want the ladders to be behind the platforms, and mario on top
- H, Mario
    - order in layer: 0
- H, Platform(s)
    - order in layer: -10
- H, Ladder(s)
    - order in layer: -20
- should approx. look like
- <img src="056-Level_1_Layout.png" width="500">

# Create Player Controller 
- A; create folder scripts
- Edit-Project Settings; Editor
    - Root namespace: DonkeyKong
- rclick A, Scripts create Mono; name: Player
- (also, I sometimes say PlayerController, but author doesn't; its fine)
- (also, I could call it CharacterController; I have a namespace :-) )
- (also, author version predates mono option; poor him)
- we will need to wing it a bit
- open A, Scripts, Player 
- do the 7,17d thing
- add using
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine.InputSystem;
</pre>
- and we will add some basic key controls for now
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void Update()
        {
            if (Keyboard.current.aKey.isPressed)
            {
                Debug.Log("Player::Update aKey pressed.");
            }
            if (Keyboard.current.dKey.isPressed) 
            {
                Debug.Log("Player::Update dKey pressed.");
            }
        }
</pre>
- save, iunity
- drag tghe Player script onto Mario PREFAB!
- ok, back to the tutorial
- open Player script
- add a rigidbody
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private Rigidbody2D rigidbody;
        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }
</pre>
- oh my, his input stuff is a wee bit outdated
- ok doke, lets modernise
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public InputAction moveAction;
        private Vector2 direction;
</pre>
- add to the Awake
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            moveAction = InputSystem.actions.FindAction("Move");
</pre>

- add to the Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void Update()
        {
            Vector2 input = moveAction.ReadValue<Vector2>();

            direction.x = input.x;
            direction.y = input.y;
        }
</pre>
- save, unity
- author refers to Input Actions under project settings
- its different these days, but its there
- and you an see the WASD default settings, and you can change them, if you wanted.
- FWIW; you can find these under A, Settings, InputSyetem\_Actions
- anyways, with this modern tweaking, things should progress as intended.
- reopen script
- lets add a speed we can edit in unity
- so an SF (author uses public, avoid that in 2026 as not best practice)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private float moveSpeed = 1.0f;
</pre>
- then adjust dirfection by movespeed
- (QUESTION: should we include deltaTime here? )
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            direction.x = input.x * moveSpeed;
            direction.y = input.y * moveSpeed;
</pre>
- ah, he does the actual movement in FixedUpdate, so we don't need deltaTime
- smart
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void FixedUpdate()
        {
            rigidbody.MovePosition(rigidbody.position + direction * Time.fixedDeltaTime);
        }
</pre>
- save, unity, test
- omg, spinning mario
- H, Mario
    - Constraints; freeze Rotation; [x] Z
- in the script, remove line
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            //direction.y = input.y * moveSpeed;
</pre>
- after tests, we determine speed of 3 is good
- lets fix the direction he is facing
- opwn script
- in update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            if (direction.x > 0f)
            {
                transform.eulerAngles = Vector3.zero;
            } else if (direction.x < 0f) 
            {
                transform.eulerAngles = new Vector3(0, 180f, 0); 
            }
</pre>
- test that
- ok, need jumping
- add SF for jump strength
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
[SerializeField] private float jumpStrength = 4.0f;
</pre>
- gah, we need to add some jazz
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
      private InputAction jumpAction;
...

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            moveAction = InputSystem.actions.FindAction("Move");
            jumpAction = InputSystem.actions.FindAction("Jump"); // <-- HERE
        }
...
        private void Update()
        {
            Vector2 input = moveAction.ReadValue<Vector2>();

            if (jumpAction.WasPressedThisFrame())
            {

            } else
            {
                direction += Physics2D.gravity * jumpStrength;
            }
...
	    direction.y = Mathf.Max(direction.y, -1f);

</pre>
- save, unity, test - now we cant move left/right while on the ground/platform
- and rtemove the gravity ojn the ri mario
- H, Mario
    - Gravity Scale: 0
    - Angular Drag: 0

# Grounding
- so are we on the ground?
- open PLayer
- add CHeckCollision method
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
    private Collider2D collider;
    private Collider2D[] results;
...
        // in awake
        collider = GetComponent<Collider2D>();
        results = new Collider2D[4]; // how many things mario can collide with
...

        private void CheckCollision()
        {
            Vector2 size = collider.bounds.size;
            size.y += 0.1f; // make collider check a wee bit bigger
            size.x /= 2f;   // make collider check thinner

            int amount = Physics2D.OverlapBoxNonAlloc(
                             transform.position,
                             size,
                             0f,
                             results);
            for (int i =0; i < amount; i++) 
            {
             
            }
                    
        }


</pre>
- pause: OverlapBoxNonAlloc is deprecated.
- toss a filter, and call OverlapBox:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            int amount = Physics2D.OverlapBox(
                             transform.position,
                             size,
                             0f,
                             ContactFilter2D.noFilter, // <-- HERE
                             results);
</pre>
- probably worth noting we could actually start using layers here
- but author has chosen not to, so that is ok
- add a call to CheckCollision in Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void Update()
        {
            CheckCollision();
...
</pre>
- haha; author has decided to add layers
- I agree
- so save, unity
- grab a platform (or any thing really)
- Layers, add layers:
    Ground
- assign Ground to platform prefab (so its on everything)
- hmm, we need a Layers class now (author doesn't do this, its a me thing)
- A, Scripts; create mono; name it Layers
- open it
- 7,17d 
- and assemble
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace DonkeyKong
{
    public class Layers : MonoBehaviour
    {
        // Built in layers
        public const int Default = 0;
        public const int TransparentFX = 1;
        public const int IgnoreRaycast = 2;
        public const int Water = 4;
        public const int UI = 5;

        // Custom Layers
        public static readonly int Ground = LayerMask.NameToLayer("Ground");
    }
}
</pre>
- couple of things here
- since author has chosen to use Layers, we can use the layer filtering
- he wouldn't have had access to it back then, so 
- add a filter member var
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
private Collider2D[] results;
private ContactFilter2D filter; //<--- HERE
</pre>
- in Awake, add (note, we can grab as many layers as we want)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
    filter.SetLayerMask(Layers.Ground); // , "Platform", "Walls"));
    filter.useLayerMask = true;
</pre>
- then in Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
    int amount = Physics2D.OverlapBox(
                     transform.position,
                     size,
                     0f,
                     filter,  // <-- HERE
                     results);
</pre>
- I got curious about what filtering could do
- oh, also this:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
By default, a newly declared ContactFilter2D has useTriggers = false. That means this will automatically ignore trigger colliders on the Ground layer. If you ever want it to detect triggers too, just add groundFilter.useTriggers = true; inside Awake().
</pre>
- not sure what the author intends to do, but we may need to check trigger 
- eg) ladders. 
- hmm, actually, that seems likely.
- ok, lets (finally) check for grounded
- add a variable to track that
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
private bool grounded = false;
</pre>
- then, in CheckCollision for loop
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            grounded = false;
...
            for (int i =0; i < amount; i++) 
            {
                 GameObject hit = results[i].gameObject;
                 if (hit.layer == Layers.Ground) 
                 {
                     grounded = hit.transform.position.y
                                < (transform.position.y -0.5f);
                 }
             
            }
</pre>
- ok, now we have a a boolean we can check in Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            if (grounded && jumpAction.WasPressedThisFrame())
...
            if (grounded) direction.y = Mathf.Max(direction.y, -1f);
</pre>
- author doesnt want mario to bump his head. 
- so, toggle collision 
- in CheckCollision
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        if (hit.layer == Layers.Ground)
        {
            grounded = hit.transform.position.y 
                < (transform.position.y - 0.5f);
            Physics2D.IgnoreCollision(collider, results[i], !grounded); // <-- HERE
        }
</pre>
- save, uity
- uhm, the filter breaks everything, so just do the noFilter option for now
- yah, I dunno. 

# Climbing
- add a ladder layer
- add layer to Layers
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public static readonly int Ladder = LayerMask.NameToLayer("Ladder");
</pre>
- check for ladder in Player script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private bool climbing = false; 
...
        private void CheckCollision()
        {
            climbing = false;
...

                    Physics2D.IgnoreCollision(collider, results[i], !grounded);
                } else if (hit.layer == Layers.Ladder)
                {
                    climbing = true;
                }
</pre>
- next check in Update
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void Update()
        {
            CheckCollision();

            Vector2 input = moveAction.ReadValue<Vector2>();

            if (climbing)
            {
                direction.y = input.y * moveSpeed;
            }
            else
            {
                if (grounded && jumpAction.WasPressedThisFrame())
                {
                    direction = Vector2.up * jumpStrength;
                }
                else
                {
                    direction += Physics2D.gravity * Time.deltaTime;
                }
            }
...
</pre>
- hmm, how do you (do you?) go down ladders?
- guess not :-)

# Animation
- whoa. author is not using Animation tool. Did it not exist then?
- that's ok; this is interesting.
- script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] runSprites;
        private int spriteIndex;
        [SerializeField] private Sprite climbSprite;
</pre>
- in awake
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            spriteRenderer = GetComponent<SpriteRenderer>();
</pre>
- add a placeholder at the bottom
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void AnimateSprite()
        {

        }
</pre>
- ok; quick note here.
- We should probably use a coroutine instead of InvokeRepeating
- author would not have had option
- for now:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnEnable()
        {
            InvokeRepeating(nameof(AnimateSprite), 1f/12f, 1f/12f);
        }
        private void OnDisable()
        {
            CancelInvoke();
        }
</pre>
- now fill out the AnimateSprite
- (Its interesting that we have Booleans we could use in Animator; hmm)
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void AnimateSprite()
        {
            if (climbing)
            {
                spriteRenderer.sprite = climbSprite;
            } else
            {
                spriteIndex++;
                if (spriteIndex >= runSprites.Length)
                {
                    spriteIndex = 0;
                }
                spriteRenderer.sprite = runSprites[spriteIndex];

            }

        }
</pre>
- save, unity
- need to assign some sprites to Mario
- <img src="056-Player_Script_Sprites_Params.png" width="400">
- test, nice; but he should stop animation when not running
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            if (climbing)
            {
                spriteRenderer.sprite = climbSprite;
            } else if (direction.x !=0f)
            {
                spriteIndex++;
                if (spriteIndex >= runSprites.Length)
                {
                    spriteIndex = 0;
                }
                spriteRenderer.sprite = runSprites[spriteIndex];
            } else
            {
                spriteRenderer.sprite = runSprites[0];
            }

</pre>
- this works, lets coroutines though
- add using
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using System.Collections;
</pre>
- add SF
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
    [SerializeField] private float frameDelay = 1f / 12f;
</pre>
- mod enable/disable
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnEnable()
        {
            StartCoroutine(AnimateSprite());
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
</pre>
- add a coroutine
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private IEnumerator AnimateSprite()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(frameDelay);

                if (climbing)
                {
                    spriteRenderer.sprite = climbSprite;
                }
                else if (direction.x != 0f)
                {
                    spriteIndex = (spriteIndex + 1) % runSprites.Length;
                    spriteRenderer.sprite = runSprites[spriteIndex];
                }
                else
                {
                    spriteRenderer.sprite = runSprites[0];
                }
            }
        }
</pre>
- well, I guess this is better. (its identical in test though)
- :-)
- <img src="056-Unity_Mario_DK_Running.gif" width="500">


# Barrels
https://youtu.be/8qciEnDt-n8?t=3388

- rclick A, Scripts; create Mono; name Spawner
- open Spawner
- I am going to ignore most of authors initial code
- and use coroutines
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;
using System.Collections;

namespace DonkeyKong
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private float minTime=2f;
        [SerializeField] private float maxTime=4f;

        private void OnEnable()
        {
            StartCoroutine(Spawn());
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
        private IEnumerator Spawn()
        {
            while (true)
            {
                float waitTime = Random.Range(minTime, maxTime);
                yield return new WaitForSecondsRealtime(waitTime);
                Instantiate(prefab, transform.position, Quaternion.identity);
            }
        }

    }
}

</pre>
- save, unity
- H; add empty; name it Spawner
    - Position: -3.5 4.5 0
    - add comp: Spawner
    - assign A, Prefabs to Prefab
- A, Prefabs, Barrel
    - Scale: .8 .8 1
- observe that barrels are generated and roll off into oblivion
- so... lets add an invisible wall.
- add a left and right barrier (so empty, collider) so balls bounce off
- the barrels are terribly slow, so lets pump it up
- A, Scripts; add mono; name Barrel
- open Barrel
- 7,17d
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace DonkeyKong
{
    public class Barrel : MonoBehaviour
    {
        private Rigidbody2D rigidbody;
        [SerializeField] private float speed = 5f;

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.layer == Layers.Ground)
            {
                // note: .right refers to the diretion of the red vector. 
                // we rotated the platforms so the the red vector points
                // downhill.
                rigidbody.AddForce(collision.transform.right * speed, ForceMode2D.Impulse);

            }
        }
    }
}
</pre>
- save, unity
- test, oh how game like

## Personal Aside
- H; create Empty; name BottomBarrier
    - Position -3.5 -8 0
    - add comp: Box Collider 2D
    - Is Trigger [x]
    - Size: 13 1
    - add comp: BottomBarrier  (new script)
- open script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace DonkeyKong
{
    public class BottomBarrier : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            Destroy(collision.gameObject);
        }
    }
}
</pre>
- save, unity
- this should get rid of barrels that fall through
- not sure what the author's plans are for this
- we can always adjust

    
# Game Manager
https://youtu.be/8qciEnDt-n8?t=4038
- first set up some tags
- need a Obstacle tag 
- need a Objective tag
- tag Barrel and DonkeyKong as Obstacles
- tag Princess Pauline as Objective
- add the Tags script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
namespace DonkeyKong
{
    public static class Tags
    {
        // Built-in Unity Tags
        public const string Untagged = "Untagged";
        public const string Respawn = "Respawn";
        public const string Finish = "Finish";
        public const string EditorOnly = "EditorOnly";
        public const string MainCamera = "MainCamera";
        public const string Player = "Player";
        public const string GameController = "GameController";

        // Custom Project Tags
        public const string Obstacle = "Obstacle";
        public const string Objective = "Objective";
    }
}
</pre>
- next, add some collision handling in Player
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag(Tags.Obstacle))
            {
                enabled = false;
                GameManager.Instance.LevelFailed();
            } else if (collision.gameObject.CompareTag(Tags.Objective)) 
            {
                enabled = false;
                GameManager.Instance.LevelComplete();
            }
        }
    }
</pre>
- oop, better add a GameManager script
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine;

namespace DonkeyKong
{
    public class GameManager : MonoBehaviour
    {
        private int lives = 3;
        private int score = 0;

        private static GameManager instance;
        public static GameManager Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        private void Start()
        {
            NewGame();
        }
        private void NewGame()
        {
            Debug.Log("GameManager::NewGame called.");

            lives = 3;
            score = 0;
            // .. load level ... @todo
        }
        public void LevelComplete()
        {
            Debug.Log("GameManager::LevelComplete called.");
            score += 1000; // apply level bonus

            // ... load next level ... @todo

        }
        public void LevelFailed()
        {
            Debug.Log("GameManager::LevelFailed called.");
            lives--; 
            if (lives <=0)
            {
                // game over
                NewGame();
            } else
            {
                // ... reload current level 
            }
        }

    }
    
}

</pre>


# Level Loading
https://youtu.be/8qciEnDt-n8?t=4514
- duplicate A,Scenes,Level1; name Level2
- dclick A,Scenes,Level2 (open it)
- H, select all Platforms
    - Color: 00A7F3
- H, select all Ladders
    - Color: F27100
- A,Scenes; create scene, name : Preload
- oh, we don't need to do this.  We use DontDestroyOnLoad(gameObject);
- actually, lets go ahead and learn this
- remove H, GameManager from Level1 and Level2 
- open (dclick) A, Scenes, Preload
- H; create empty; name GameManager
    - add comp: GameManager
- delete H, MainCamera 
- file-build profiles
- make sure all scenes are in scenews in build
- you can drag them in
- order them: Preload, Level1, Level2
- <img src="056-Build_Settings_Scene_List.png" width="500">
- open GameManager
- add using
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using UnityEngine.SceneManagement;
</pre>
- author adds the DontDestroyOnLoad(gameObject); in Start
- (I already have it in Awake, which should be fine)
- in NewGame
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void NewGame()
        {
            Debug.Log("GameManager::NewGame called.");

            lives = 3;
            score = 0;
            LoadLevel(1);
        }
</pre>
- I assume author is going to append that index to "Level" ?
- Nope, If you look at the Scene List (above) he is referring to the 
- index on the right. Preload is 0, Level1 is 1 etc
- so LevelComplete is ...oh wait
- add a variable to track current level
- up near score and lives add level:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private int level = 0;
</pre>
- now LevelComplete gets
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void LevelComplete()
        {
            Debug.Log("GameManager::LevelComplete called.");
            score += 1000; // apply level bonus
            int nextlevel = level + 1;
            if (nextlevel < SceneManager.sceneCountInBuildSettings)
            {
                LoadLevel(nextlevel);
            } else
            {
                LoadLevel(1);
            }

        }
</pre>
- LevelFailed becomes:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void LevelFailed()
        {
            Debug.Log("GameManager::LevelFailed called.");
            lives--; 
            if (lives <=0)
            {
                // game over
                NewGame();
            } else
            {
                // ... reload current level 
                LoadLevel(level);  // <-- HERE
            }
        }
</pre>
- note: author using more Invoke 
- we just want a pause between scenes
- we could create a coroutine... and a method ... and... or :
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private async void LoadLevel(int index)
        {
            level = index;
            Camera camera = Camera.main;
            if (camera != null) // note: this will happen, in Preload
            {
                camera.cullingMask = 0;
            }
            await Awaitable.WaitForSecondsAsync(1f, destroyCancellationToken);
            SceneManager.LoadScene(level);

        }
</pre>
- save unity
- NOTE: You HAVE TO run the game from the Preload Scene
- (or there is no GameManager)

# Add UI to the Preload screen
- H; add Camera
    - Background Type: Solid Color
    - Background: 000000
- rclick H; create UI, Canvas; rename MainCanvas
    - UI Scale Mode: Scale with Screen Size
    - Reference Resolution: 1920 x 1080
- rclick H, MainCanvas; add UI, Panel; rename Panel
    - Color; set alpha to 0
    - Left: 0 Top: 0 PosX: 0
    - Right: 0 Bottom: 0
    - Pivot: 0.5 0.5 (so the upper left corner)
- rclick H, MainCanvas, Panel; add UI, Text; rename Title
    - Left: 0 Top: 0 PosX: 0
    - Right: 0 Bottom: 0
    - Anchors Min: 0 0
    - Max: 1 0.9
    - Pivot: 0.5 0.5
    - Text: Loading
    - AutoSize [x] 

## Fix the font
- A; create folder Fonts
- drag in PressStart2P-Regular.ttf
- (you can get that font from [link](https://fonts.google.com/specimen/Press+Start+2P))
- rclick the font, TextMeshpro, SDF
- hmm. adding test
- H, MainCanvas,Panel,Title
    - Font Asset : Press2Start2P
    - Width: 400

# Add Sound
- create A, Sounds
## Background
- drag in DonkeyKongBackground.ogg (or whatever you can find)
- open Level1
- H; add Audio Source
    - Audio Generator: DonkeyKongBackground
    - Loop [x]
    - Pitch: 0.9
    - Volume: .25
- repeat for Level2, if you want

## Sound Effects
- grab some more sounds. I just dug around on previous work
    - Death Noise
    - Jump Noise
    - Success Noise
- truthfully, these noises are awful
- and free
- and already on my hard drive
- (no seriously, you are lucky I didn't use the tetris background song)
- ok, we are going to need an AudioManager
- might as well make it a donotdestory singletone and drop it on Preload
- create the script AudioManager
- toss in the usual singleton stuff
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private static AudioManager instance;
        public static AudioManager Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
</pre>
- for each sound, we will need some SFs
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [Header("Death SFX")]
        [SerializeField] private AudioClip deathClip;
        [SerializeField][Range(0, 1f)] private float deathVolume = 0.5f;   //0 to 1

        [Header("Jump SFX")]
        [SerializeField] private AudioClip jumpClip;
        [SerializeField][Range(0, 1f)] private float jumpVolume = 0.5f;   //0 to 1

        [Header("Success SFX")]
        [SerializeField] private AudioClip successClip;
        [SerializeField][Range(0, 1f)] private float sucessVolume = 0.5f;   //0 to 1
</pre>
- then we just add accessors for each effect
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void PlayDeathSFX()
        {
            if (deathClip == null) return;
            AudioSource.PlayClipAtPoint(deathClip,
                Camera.main.transform.position,
                deathVolume);
        }

        public void PlayJumpSFX()
        {
            if (jumpClip == null) return;
            AudioSource.PlayClipAtPoint(jumpClip, 
                Camera.main.transform.position, 
                jumpVolume);
        }
        public void PlaySuccessSFX()
        {
            if (successClip == null) return;
            AudioSource.PlayClipAtPoint(successClip, 
                Camera.main.transform.position, 
                successVolume);
        }
</pre>
- save, unity
- H; create Empty; name AudioManager 
    - add comp: AudioManager (script)
- configure:
- <img src="056-AudioManager_Settings.png" width="400">
- go into GameManager
- assign:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">

        public void LevelFailed()
        {
            AudioManager.Instance.PlayDeathSFX();
</pre>
- and:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">

        public void LevelComplete()
        {
            AudioManager.Instance.PlayJumpSFX();

</pre>
- go into Player
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
                if (grounded && jumpAction.WasPressedThisFrame())
                {
                    AudioManager.Instance.PlaySuccessSFX();
                    direction = Vector2.up * jumpStrength;
                }
</pre>
- save, unity, test
- the sounds are bad as expected. :-)

#  Need A Score on Levels
- for each barrel that escapes, add 10 pts
- for each level, add a 1000 pt bonus
- Lets put a UI on Preload
- easy, just cut and paste MainCanvas from Preload
- then move Title to 600, 650
- then change Text to 00000
- then change Title to Score
- then change MainCanvas(1) to ScoreCanvas
- add a script to ScoreCanvas called ScoreCanvas
- make it a singleton
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private static ScoreCanvas instance;
        public static ScoreCanvas Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
</pre>
- add TMP capability
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
using TMPro;
</pre>
- add access to the text field
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI ScoreText;

</pre>
- add an accessor
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void SetScore(int score)
        {
            ScoreText.text = score.ToString("000000");
        }
</pre>
- save, unity, assign Score Text
- open GameManager
- add a call:
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void LevelComplete()
        {
            AudioManager.Instance.PlaySuccessSFX();

            Debug.Log("GameManager::LevelComplete called.");
            score += 1000; // apply level bonus
            ScoreCanvas.Instance.SetScore(score); // <--- here

</pre>
- oh, and newgame
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void NewGame()
        {
            Debug.Log("GameManager::NewGame called.");

            lives = 3;
            score = 0;
            ScoreCanvas.Instance.SetScore(score);
            LoadLevel(1);
            
        }
</pre>
- save, unity, test , watch as score goes up by one ever level
- next, lets give 10 pts per barrel that hits the bottom barrier
- in GameManager, add
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void BarrelEscaped()
        {
            score += 10;
            ScoreCanvas.Instance.SetScore(score);
        }
</pre>
- and in BottomBarrier
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        private void OnTriggerEnter2D(Collider2D collision)
        {
            GameManager.Instance.BarrelEscaped(); // <-- HERE
            Destroy(collision.gameObject);
        }
</pre>
- we can do same thing with lives 
- dupe Score
- move to 800, 600
- set text to 00 (assuming you neve get more than 99 lives)
- open ScoreCanvas (which isn't well named anymore, but meh)
- add SF
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        [SerializeField] private TextMeshProUGUI LivesText;
</pre>
- add an accessor
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
        public void SetLives(int lives)
        {
            LivesText.text = lives.ToString("00");
        }
</pre>
- open GameManager
- add 
<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px">
            ScoreCanvas.Instance.SetLives(lives);
</pre>
- in NewGame
- in LevelFailed
- save, unity, assign Score Lives field
- test
- hmm - still seing double deaths
- anyway
- <video src="056-Unity_Donkey_Kong_Demo.mp4" controls width="300">



    
# Attic
<img src="056-AudioManager_Settings.png" width="500">

<pre style="background-color: #505050; color: #ffffff; padding:15px; margin:5px"></pre>

<video src="056-Unity_Donkey_Kong_Demo.mp4" controls width="300">



