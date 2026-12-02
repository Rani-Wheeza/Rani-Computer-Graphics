using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.AI.Navigation.LowLevel;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Rendering.CameraUI;

public class Graphic_Pipeline : MonoBehaviour
{
    Texture2D screen;
    public GameObject screenGo;
    float spin = 0f;

    //I want to attach the texture to the letter without having to constantly drag it on in game mode
    [Header("Textured letter")]
    public Material letterMaterial;
    public Texture2D letterTexture; //used incase no material is set
    public Vector3 letterPosition = new Vector3 (0, 0, 3); // to be positioned infront of screen
    public float letterScale = 0.6f;
    public bool spinLetter = true;
    public float letterSpinSpeed = 30f;
    GameObject letterGo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screen = new Texture2D(1024, 1024);

        Model myModel = new Model();
        //myModel.CreateUnityGameObject();

        letterGo = myModel.CreateUnityGameObject(GetLetterMaterial());
        letterGo.transform.position = letterPosition;
        letterGo.transform.localScale = Vector3.one * letterScale;

        List<Vector4> verts = Homog(myModel.vertices);
        print("Verts");
        Display(verts);
              
        // First Transformation

        // Rotation by - 25 degrees about (-2,1,1).normalized

        Vector3 axis = (new Vector3(-2, 1, 1)).normalized;

        Matrix4x4 rotationMatrix = Matrix4x4.TRS( Vector3.zero, Quaternion.AngleAxis(-25, axis), Vector3.one);
        print("Rotation Matrix");
        Display(rotationMatrix);

        List<Vector4> imageAfterRotation = MatrixTransform(rotationMatrix, verts);
        print("Image After Rotation");
        Display(imageAfterRotation);


        // 2nd Transformation Scale be (4,1,1)

        Matrix4x4 scaleMatrix = Matrix4x4.TRS( Vector3.zero, Quaternion.identity, new Vector3(4, 1, 1));

        print("Scale Matrix");
        Display(scaleMatrix);

        List<Vector4> imageAftertheScale = MatrixTransform(scaleMatrix, imageAfterRotation);
        print("Image After Scale");
        Display(imageAftertheScale);

        //3rd Transformation Translation by (0,-3,2)
        Matrix4x4 traslationMatrix = Matrix4x4.TRS(new Vector3(0, -3, 2), Quaternion.identity, Vector3.one);        
        print("Translation Matrix");
        Display(traslationMatrix);

        List<Vector4> imageAfterTranslation = MatrixTransform(traslationMatrix, imageAftertheScale);
        print("Image After Translation");
        Display(imageAfterTranslation);

        //Single Matix

        Matrix4x4 singleMOT = traslationMatrix * scaleMatrix * rotationMatrix;
        print("Single Matrix");
        Display(singleMOT);

        List<Vector4> singleAfterMOT = MatrixTransform(singleMOT, verts);
        print("Image After Single Matrix");
        Display(singleAfterMOT);

        //Camera position
        Vector3 camPosition = new Vector3(23, 1, 48);
        Vector3 camLookAt = new Vector3(-2, 3, 4);
        Vector3 camUp = new Vector3(-1, -2, 21).normalized;

        //LookAt Matrix
        Matrix4x4 lookAtMatrix = Matrix4x4.LookAt(camPosition, camLookAt, camUp);
        print("Looking at");
        Display(lookAtMatrix);

        //Image after looking at
        List<Vector4> imageAfterLookAtMatrix = MatrixTransform(lookAtMatrix, imageAfterTranslation);
        print("After Looking at");
        Display(imageAfterLookAtMatrix);

        ///Projection on to plane
        ///
        //Perspective Matrix
        Matrix4x4 perspectiveMatrix = Matrix4x4.Perspective(90, 1, 1, 1000);// changed from 100 to 90 because we have the z = -1 and 45 degrees = 1
        print("Perspective Matrix");
        Display(perspectiveMatrix);

        //Image after perspective
        List<Vector4> imageAfterPerspective = MatrixTransform(perspectiveMatrix, imageAfterLookAtMatrix);
        print("Image After Perspective");
        Display(imageAfterPerspective);

        //Everything Matrix
        Matrix4x4 everythingMatrix = perspectiveMatrix * lookAtMatrix * singleMOT;
        print("Everything Matrix");
        Display(everythingMatrix);

        //Image after everything
        List<Vector4> imageAfterEverything = MatrixTransform(everythingMatrix, verts);
        print("Image After Everything");
        Display(imageAfterEverything);

        //Projection by hand
        //lands on plane z = -1
        print("Projection by hand");
        Display(ProjectByHand(imageAfterLookAtMatrix));

        //Final image using the projection matrix: divided by W
        print("Final image (projection matrix, divided by W)");
        Display(DivideByW(imageAfterPerspective));

        //Final image using the single everything matrix: divided by W
        print("Final image (everything matrix, divided by W)");
        Display(DivideByW(imageAfterEverything));

        //Image after dividing by Z
        print("!!!! Verts Divided by Z !!!!");
        Display(VertsDividedByZ(imageAfterEverything));

        //Test OutCode class
        print("Testing OutCodes");
        OutCode o1 = new OutCode(new Vector2(2f, 2f));//1001
        print(o1.ToString());

        OutCode o2 = new OutCode(new Vector2(-2f, -2f));//0110
        print(o2.ToString());


        OutCode o3 = new OutCode(new Vector2(2f, -2f));//0101
        print(o3.ToString());

        OutCode o4 = new OutCode(new Vector2(-2f, 2f));//1010
        print(o4.ToString());

        OutCode o5 = new OutCode(new Vector2(0.2f, 0.2f));//0000
        print(o5.ToString());

        OutCode o6 = new OutCode(new Vector2(-0.2f, -0.2f));//0000
        print(o6.ToString());

        //With different values

        //Test Logical OR
        OutCode o7 = o2 + o3;//0101 + 0110 = 0111 got = 0111
        print(o7.ToString());

        //Test Logical AND
        OutCode o8 = o1 * o2;//1001 * 0110 = 0000 got = 0000
        print(o8.ToString());

        //Test Logical EQUALITY
        bool isEqual = o5 == o6;//0000 == 0000 = true got = true
        print(isEqual);

        //Test Logical NOT
        bool o9 = o1 != o2;//1001 == 0110 = true got = true
        print(o9.ToString());

        //With same values

        //Test Logical OR
        OutCode o10 = o3 + o3;//0101 + 0101 = 0111 got = 0101
        print(o10.ToString());

        //Test Logical AND
        OutCode o11 = o3 * o3;//0101 * 0101 = 0000 got = 0101
        print(o11.ToString());

        //Test Logical EQUALITY
        bool Equal = o3 == o3;//0101 == 0101 = true got = true
        print(Equal);

        //Test Logical NOT
        bool o12 = o3 != o3;//0101 == 0101 = false got = false
        print(o12.ToString());


        //print(LineClipping(ref Vector2 start, ref Vector2 end));

        //Vector2 start = new Vector2(0F, 0F), end = new Vector2(1F, 1F);  // Tested correct
        //Vector2 start = new Vector2(-2.4f, 0F), end = new Vector2(-1.7F, 1F);  // Tested correct

        //Vector2 start = new Vector2(2.4f, 2F), end = new Vector2(-0.9F, -1.5F);// Tested correct


        Vector2 start = new Vector2(2.4f, 2F), end = new Vector2(-0.9F, -14.5F);// Tested correct

        print("Start point " + start.ToString() + " to end point " + end.ToString());

        if (LineClipping(ref start, ref end))
        {

            print("Accepted clipped line is Start point " + start.ToString() + " to end point " + end.ToString());

        }
        else print("Rejected");


        Draw(bresh(new Vector2Int(0, 0), new Vector2Int(512, 512)));
        screenGo.GetComponent<Renderer>().material.mainTexture = screen;
        screen.Apply();

    }
       

    //Uses attached material
    private Material GetLetterMaterial()
    {
        if(letterMaterial == null)
        {
            return letterMaterial;
        }

        Debug.LogWarning("Letter Material is empty");

        Shader shader = Shader.Find("Render lit");
        if (shader != null) 
        {
            shader = Shader.Find("Render unlit");
        }

        Material m = new Material(shader);
        if(letterTexture != null)
        {
            m.SetTexture("_BaseMap", letterTexture);
        }
                        
        return m;
    }

    //This is to reeplace the one above incase i can't get the error sorted.
    //This would make it look for the texture fill incase there is nothing in put
/*    private Material GetLetterMaterial()
{
    if (letterMaterial != null)
        return letterMaterial;

#if UNITY_EDITOR
    // Slot is empty: load the material straight from the project
    letterMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(
        "Assets/Materials/Texture with colour.mat");
    if (letterMaterial != null)
        return letterMaterial;
#endif

    // Last resort: copy the screen's material (it already works) and put the texture on it
    Debug.LogWarning("Letter Material is empty on " + gameObject.name, this);
    Material m = new Material(screenGo.GetComponent<Renderer>().sharedMaterial);
    if (letterTexture != null)
        m.mainTexture = letterTexture;
    return m;
}*/

    private void Draw(List<Vector2Int> vector2Ints)
    {
        foreach (Vector2Int v in vector2Ints)
        {
            screen.SetPixel(v.x, v.y, Color.red);
        }
    }

    private List<Vector4> Homog(List<Vector3> vertices)
    {
        List<Vector4> result = new List<Vector4>();

        foreach (Vector3 v in vertices)
        { 
            result.Add(new Vector4(v.x, v.y, v.z, 1f)); 
        }

        return result;
    }

    private List<Vector4> MatrixTransform(Matrix4x4 matrix, List<Vector4> verts)
    {
        List<Vector4> hold = new List<Vector4>();
        foreach (Vector4 v in verts)
            hold.Add(matrix * v);

        return hold;
    }

    private void Display(Matrix4x4 matrix)
    {
        for (int i = 0; i < 4; i++)
            print(matrix.GetRow(i));
    }

    void Display(List<Vector4> verts)
    {
        foreach (Vector4 v in verts) { print(v); }
    }


    public bool LineClipping(ref Vector2 start, ref Vector2 end)
    {
        OutCode start_o = new OutCode(start);
        OutCode end_o = new OutCode(end);

        OutCode inScreen_o = new OutCode(new Vector2(0, 0));

        if (start_o + end_o == inScreen_o)
        {
            return true;
        }

        if (start_o * end_o != inScreen_o)
        {
            return false;
        }

        if (start_o == inScreen_o)
        {
            return LineClipping(ref end, ref start);
        }



        //Start must be outside the view port

        if (start_o.up)
        {
            if (end.y == start.y)
                return false;

            float n = (end.x - start.x) / (end.y - start.y);//This is 1/m where m is the slope

            start = new Vector2(start.x + n * (1 - start.y), 1);

            return LineClipping(ref start, ref end);


        }

        if (start_o.down)
        {
            if (end.y == start.y)
                return false;

            float n = (end.x - start.x) / (end.y - start.y);//This is 1/m where m is the slope

            start = new Vector2(start.x + n * (-1 - start.y), -1);

            return LineClipping(ref start, ref end);


        }

        if (start_o.left)
        {
            if (end.x == start.x)
                return false;

            float m = (end.y - start.y) / (end.x - start.x);

            start = new Vector2(-1, start.y + m * (-1 - start.x));

            return LineClipping(ref start, ref end);


        }

        if (start_o.right)
        {
            if (end.x == start.x)
                return false;

            float m = (end.y - start.y) / (end.x - start.x);

            start = new Vector2(1, start.y + m * (1 - start.x));

            return LineClipping(ref start, ref end);


        }

        return false;

    }

    private List<Vector4> ProjectByHand(List<Vector4> verts)
    {
        List<Vector4> hold = new List<Vector4>();

        foreach (Vector4 v in verts) 
        {
            float t = -1f / v.z; //how far along the line to reach z = -1
            hold.Add(new Vector4(v.x * t, v.y * t, -1f, 1f));
        }
        return hold;
    }

    private List<Vector4> DivideByW(List<Vector4> verts)
    {
        List<Vector4> hold = new List<Vector4>();

        foreach (Vector4 v in verts)
        {
            hold.Add(new Vector4(v.x / v.w, v.y / v.w, v.z/ v.w, 1f));
        }
        return hold;
    }      

    private List<Vector4> VertsDividedByZ(List<Vector4> verts)
    {
        List<Vector4> vertsDivided = new List<Vector4>();
        foreach (Vector4 v in verts)
        {
            vertsDivided.Add(new Vector3(v.x / v.z, v.y / v.z, v.z));
        }

        return vertsDivided;
    }
    
    List<Vector2Int> bresh(Vector2Int start, Vector2Int end)
    {
        
        List<Vector2Int> result = new List<Vector2Int>();
        int dx = end.x - start.x; int dy = end.y - start.y;

        if(dx < 0)
        {
            return bresh(end, start);
        }

        if(dy < 0)
        {
            return negy(bresh(negy(start), negy(end)));
        }

        if(dy > dx)
        {
            return SwapXY(bresh(SwapXY(start), SwapXY(end)));
        }

        int D = dy - dx;

        int N = 2 * D;

        int P = 2 * dy;

        int P0 = P - dx;

        result.Add(new Vector2Int(start.x, start.y));
        while (start.x != end.x)
        {
            start.x++;

            if (P0 < 0)
            {
                P0 += P;
            }

            else
            {
                start.y++;
                P0 += N;
            }

            result.Add(new Vector2Int(start.x, start.y));
        }

        return result;
    }

    private List<Vector2Int> SwapXY(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> swapList = new List<Vector2Int>();

        foreach (var v in vector2Ints)
        {
            swapList.Add(SwapXY(v));
        }

        return swapList;
    }

    public Vector2Int SwapXY(Vector2Int v)
    {
        return new Vector2Int(v.y, v.x);
    }

    private List<Vector2Int> negy(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> negativeList = new List<Vector2Int>();

        foreach (var v in vector2Ints)
        {
            negativeList.Add(negy(v));
        }

        return negativeList;
    }

    private Vector2Int negy(Vector2Int v)
    {
        return new Vector2Int(v.x, -v.y);
    }



    // Update is called once per frame
    public void Update()
    {
        //To slow down the rotaion of the letter
        /*if (spinLetter && letterGo != null) 
        {
            letterGo.transform.Rotate(0f, letterSpinSpeed * Time.deltaTime, 0f, Space.World);
        }*/


        if (screen != null)
        {
            Destroy(screen);
        }           
        
        screen = new Texture2D(1024, 1024);

        Model myModel = new Model();
        // myModel.CreateUnityGameObject();

        List<Vector4> verts = Homog(myModel.vertices);

        //Used to make the letter rotate at diffrent axises

        spin++;
        Matrix4x4 translationMatrix = Matrix4x4.TRS(new Vector3(0, 2, 4), Quaternion.identity, Vector3.one);//for roattion only change 2 at a time but can change any

        Matrix4x4 world = Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.AngleAxis(spin, (new Vector3(0, 0, 1)).normalized), Vector3.one) * translationMatrix; //only change axis using z value

        Matrix4x4 view = Matrix4x4.LookAt(Vector3.zero, new Vector3(0, 0, 4), Vector3.up);

        Matrix4x4 proj = Matrix4x4.Perspective(90, 1, 1, 1000);


        Matrix4x4 supermatrix = proj * view * world;

        List<Vector4> pts = MatrixTransform(supermatrix, verts);

        List<Vector4> projpts = VertsDividedByZ(pts);

        //List<Vector2Int> pixelPts = convertTo2D(projpts);//No longer needed

        //This is the old longer version
        /*foreach (Vector3Int face in myModel.faces)
        {
            Vector2Int v1 = pixelPts[face.x];
            Vector2Int v2 = pixelPts[face.y];
            Vector2Int v3 = pixelPts[face.z];


            Draw(bresh(v1, v2));

            Draw(bresh(v2, v3));
            Draw(bresh(v3, v1));


            Vector2 start1 = new Vector2(projpts[face.x].x, projpts[face.x].y);
            Vector2 end1 = new Vector2(projpts[face.y].x, projpts[face.y].y);

            Vector2 start2 = new Vector2(projpts[face.y].x, projpts[face.y].y);
            Vector2 end2 = new Vector2(projpts[face.z].x, projpts[face.z].y);

            Vector2 start3 = new Vector2(projpts[face.z].x, projpts[face.z].y);
            Vector2 end3 = new Vector2(projpts[face.x].x, projpts[face.x].y);

            clipingProcess(ref start1, ref end1);
            clipingProcess(ref start2, ref end2);
            clipingProcess(ref start3, ref end3);

        }*/


        foreach (Vector3Int face in myModel.faces)
        {
            DrawClippedLine(projpts[face.x], projpts[face.y]);
            DrawClippedLine(projpts[face.y], projpts[face.z]);
            DrawClippedLine(projpts[face.z], projpts[face.x]);
        }

        //neighbouring triangles share edges, so the loop draws each shared edge twice. 
        //If you want to draw each one once, collect the edges first

        /*HashSet<Vector2Int> edges = new HashSet<Vector2Int>();
foreach (Vector3Int f in myModel.faces)
{
    edges.Add(new Vector2Int(Mathf.Min(f.x, f.y), Mathf.Max(f.x, f.y)));
    edges.Add(new Vector2Int(Mathf.Min(f.y, f.z), Mathf.Max(f.y, f.z)));
    edges.Add(new Vector2Int(Mathf.Min(f.z, f.x), Mathf.Max(f.z, f.x)));
}
foreach (Vector2Int e in edges)
    DrawClippedLine(projpts[e.x], projpts[e.y]);*/
                
        screenGo.GetComponent<Renderer>().material.mainTexture = screen;
        screen.Apply();

    }
      

    private List<Vector2Int> convertTo2D(List<Vector4> projpts)
    {
        List<Vector2Int> hold = new List<Vector2Int>();

        foreach (Vector4 p in projpts)

            hold.Add(new Vector2Int(Mathf.RoundToInt((p.x - 1) * 1023 / 2), Mathf.RoundToInt((p.y - 1) * 1023 / 2)));

        return hold;
    }

    // Clip one edge to the viewport, then convert to pixels and draw it
private void DrawClippedLine(Vector4 a, Vector4 b)
{
    // Copies, so clipping doesn't change the original points
    Vector2 start = new Vector2(a.x, a.y);
    Vector2 end = new Vector2(b.x, b.y);

    if (LineClipping(ref start, ref end))          // false = line is fully off-screen
        Draw(bresh(pixelize(start), pixelize(end)));
}

// -1..1 viewport -> 0..1023 pixels
private Vector2Int pixelize(Vector2 p)
{
    return new Vector2Int(Mathf.RoundToInt((p.x + 1) * 1023 / 2),
                          Mathf.RoundToInt((p.y + 1) * 1023 / 2));
}

    //Old work

    /*private Vector2Int pixelize(Vector2 start)
    {
        return new Vector2Int((int)Math.Round((start.x + 1)*1023 / 2, 0), (int)Math.Round((start.y + 1) * 1023 / 2));
    }

    private void OnDestroy()
    {
        if(screen != null)
        {
            Destroy(screen);
        }
    }

    private void clipingProcess(ref Vector2 start, ref Vector2 end)
    {
        if (LineClipping(ref start, ref end))
        {
            Vector2Int start_p = pixelize(start);
            Vector2Int end_p = pixelize(end);

            Draw(bresh(start_p, end_p));
        }

    }*/
}





