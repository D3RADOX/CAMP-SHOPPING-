using UnityEngine;

namespace VegasPinball
{
    /// <summary>
    /// Builds a complete placeholder pinball table at runtime so the scene is immediately playable.
    /// Replace generated primitive meshes with authored art assets later.
    /// </summary>
    public class PinballBootstrap : MonoBehaviour
    {
        [SerializeField] private Material feltMaterial;
        [SerializeField] private Material railMaterial;
        [SerializeField] private Material accentMaterial;
        [SerializeField] private Material ballMaterial;

        [Header("Layout")]
        [SerializeField] private float tableLength = 22f;
        [SerializeField] private float tableWidth = 10f;

        private ScoreManager scoreManager;
        private LightingReactionController lightingController;

        private void Awake()
        {
            scoreManager = gameObject.AddComponent<ScoreManager>();
            lightingController = gameObject.AddComponent<LightingReactionController>();
            gameObject.AddComponent<CameraRig>();
            gameObject.AddComponent<GameHUD>();

            BuildTable();
            BuildGameplayElements();
            BuildLighting();
            BuildBall();
        }

        private void BuildTable()
        {
            GameObject tableBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tableBase.name = "Table_Base";
            tableBase.transform.SetParent(transform);
            tableBase.transform.position = new Vector3(0f, -0.5f, 0f);
            tableBase.transform.localScale = new Vector3(tableWidth, 1f, tableLength);
            tableBase.GetComponent<Renderer>().material = feltMaterial != null ? feltMaterial : CreateFallbackMaterial(new Color(0.05f, 0.05f, 0.07f));

            AddRail("Rail_Left", new Vector3(-tableWidth * 0.5f - 0.25f, 0.5f, 0f), new Vector3(0.5f, 1f, tableLength + 0.5f));
            AddRail("Rail_Right", new Vector3(tableWidth * 0.5f + 0.25f, 0.5f, 0f), new Vector3(0.5f, 1f, tableLength + 0.5f));
            AddRail("Rail_Top", new Vector3(0f, 0.5f, tableLength * 0.5f + 0.25f), new Vector3(tableWidth + 1f, 1f, 0.5f));
            AddRail("Rail_Bottom", new Vector3(0f, 0.5f, -tableLength * 0.5f - 0.25f), new Vector3(tableWidth + 1f, 1f, 0.5f));

            // Slight incline to encourage flow.
            transform.rotation = Quaternion.Euler(8f, 0f, 0f);
        }

        private void BuildGameplayElements()
        {
            BuildFlipper("Flipper_Left", new Vector3(-1.6f, 0.2f, -7f), true);
            BuildFlipper("Flipper_Right", new Vector3(1.6f, 0.2f, -7f), false);

            BuildBumper("Bumper_Center", new Vector3(0f, 0.45f, 2f), 150);
            BuildBumper("Bumper_Left", new Vector3(-2f, 0.45f, 4.2f), 100);
            BuildBumper("Bumper_Right", new Vector3(2f, 0.45f, 4.2f), 100);

            BuildRamp();
            BuildDrainAndReset();
        }

        private void BuildLighting()
        {
            var neonA = CreateNeonLight("Neon_Pink", new Color(1f, 0.1f, 0.7f), new Vector3(-3f, 5f, 0f));
            var neonB = CreateNeonLight("Neon_Blue", new Color(0.1f, 0.65f, 1f), new Vector3(3f, 5f, 0f));
            var gold = CreateNeonLight("Gold_Key", new Color(1f, 0.8f, 0.2f), new Vector3(0f, 4f, 6f));

            lightingController.RegisterReactiveLight(neonA);
            lightingController.RegisterReactiveLight(neonB);
            lightingController.RegisterReactiveLight(gold);
        }

        private void BuildBall()
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Pinball";
            ball.transform.SetParent(transform);
            ball.transform.position = new Vector3(3.7f, 0.6f, -8f);
            ball.transform.localScale = Vector3.one * 0.5f;
            ball.GetComponent<Renderer>().material = ballMaterial != null ? ballMaterial : CreateFallbackMaterial(new Color(0.9f, 0.9f, 1f));

            var rb = ball.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.drag = 0.03f;
            rb.angularDrag = 0.05f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var controller = ball.AddComponent<BallController>();
            controller.ResetPosition = new Vector3(3.7f, 0.6f, -8f);
            controller.TableOutBoundsY = -4f;
        }

        private void BuildFlipper(string flipperName, Vector3 position, bool isLeft)
        {
            var flipperRoot = new GameObject(flipperName);
            flipperRoot.transform.SetParent(transform);
            flipperRoot.transform.position = position;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(flipperRoot.transform);
            body.transform.localPosition = new Vector3(isLeft ? 0.9f : -0.9f, 0f, 0f);
            body.transform.localScale = new Vector3(1.8f, 0.3f, 0.6f);
            body.GetComponent<Renderer>().material = accentMaterial != null ? accentMaterial : CreateFallbackMaterial(new Color(1f, 0.75f, 0.2f));

            Rigidbody rb = flipperRoot.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            var flipper = flipperRoot.AddComponent<FlipperController>();
            flipper.IsLeftFlipper = isLeft;
            flipper.Key = isLeft ? KeyCode.LeftArrow : KeyCode.RightArrow;
            flipper.RestAngle = isLeft ? -25f : 25f;
            flipper.ActiveAngle = isLeft ? 35f : -35f;
            flipper.RotationSpeed = 750f;
        }

        private void BuildBumper(string name, Vector3 position, int scoreValue)
        {
            var bumper = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bumper.name = name;
            bumper.transform.SetParent(transform);
            bumper.transform.position = position;
            bumper.transform.localScale = new Vector3(1.2f, 0.4f, 1.2f);
            bumper.GetComponent<Renderer>().material = accentMaterial != null ? accentMaterial : CreateFallbackMaterial(new Color(0.8f, 0.95f, 1f));

            var trigger = bumper.AddComponent<Bumper>();
            trigger.ScoreValue = scoreValue;
            trigger.HitForce = 15f;
            trigger.Setup(scoreManager, lightingController);

            var particles = bumper.AddComponent<HitParticleEmitter>();
            particles.Tint = new Color(0.6f, 0.95f, 1f);
        }

        private void BuildRamp()
        {
            var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = "Ramp";
            ramp.transform.SetParent(transform);
            ramp.transform.position = new Vector3(-2.5f, 0.9f, -1f);
            ramp.transform.rotation = Quaternion.Euler(-16f, -25f, 0f);
            ramp.transform.localScale = new Vector3(5.5f, 0.35f, 1.3f);
            ramp.GetComponent<Renderer>().material = railMaterial != null ? railMaterial : CreateFallbackMaterial(new Color(0.75f, 0.7f, 0.5f));

            var rampScore = ramp.AddComponent<ScoringZone>();
            rampScore.ScoreValue = 250;
            rampScore.Setup(scoreManager, lightingController);

            var particles = ramp.AddComponent<HitParticleEmitter>();
            particles.Tint = new Color(1f, 0.8f, 0.4f);
        }

        private void BuildDrainAndReset()
        {
            var drain = new GameObject("Drain");
            drain.transform.SetParent(transform);
            drain.transform.position = new Vector3(0f, -0.2f, -9.7f);

            BoxCollider drainCollider = drain.AddComponent<BoxCollider>();
            drainCollider.isTrigger = true;
            drainCollider.size = new Vector3(tableWidth - 1f, 1f, 1f);

            var drainScript = drain.AddComponent<DrainZone>();
            drainScript.ScorePenalty = 0;
            drainScript.Setup(scoreManager, lightingController);
        }

        private Light CreateNeonLight(string lightName, Color color, Vector3 position)
        {
            var go = new GameObject(lightName);
            go.transform.SetParent(transform);
            go.transform.position = position;

            Light lightComponent = go.AddComponent<Light>();
            lightComponent.type = LightType.Point;
            lightComponent.range = 16f;
            lightComponent.intensity = 4f;
            lightComponent.color = color;

            var pulse = go.AddComponent<LightPulse>();
            pulse.BaseIntensity = 3.5f;
            pulse.PulseIntensity = 6f;
            pulse.PulseSpeed = 3f;

            return lightComponent;
        }

        private void AddRail(string railName, Vector3 position, Vector3 scale)
        {
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = railName;
            rail.transform.SetParent(transform);
            rail.transform.position = position;
            rail.transform.localScale = scale;
            rail.GetComponent<Renderer>().material = railMaterial != null ? railMaterial : CreateFallbackMaterial(new Color(0.55f, 0.45f, 0.25f));
        }

        private Material CreateFallbackMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            material.SetFloat("_Metallic", 0.85f);
            material.SetFloat("_Glossiness", 0.95f);
            return material;
        }
    }
}
