/*
    Mariem Naeem Senada 
    2022170419
    SC
    Section 5
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Tao.OpenGl;


using GlmNet;


using System.IO;
using System.Diagnostics;

namespace Graphics
{
    class Renderer
    {
        Shader sh;

        uint triangleBufferID;
        uint xyzAxesBufferID;
        uint tvBufferID;
        //3D Drawing
        mat4 ModelMatrix;
        mat4 ViewMatrix;
        mat4 ProjectionMatrix;

        int ShaderModelMatrixID;
        int ShaderViewMatrixID;
        int ShaderProjectionMatrixID;

        const float rotationSpeed = 1f;
        float rotationAngle = 0;

        public float translationX = 0,
                     translationY = 0,
                     translationZ = 0;

        Stopwatch timer = Stopwatch.StartNew();

        vec3 triangleCenter;
        Texture TV;
        public void Initialize()
        {
            string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.FullName;
            sh = new Shader(projectPath + "\\Shaders\\SimpleVertexShader.vertexshader", projectPath + "\\Shaders\\SimpleFragmentShader.fragmentshader");
            TV = new Texture(projectPath + "\\texture\\TV.jpg", 3);

            Gl.glClearColor(0, 0, 0.4f, 1);

            float[] triangleVertices = {
                 
		        

		        //Axis
		        //x
		        0.0f, 0.0f, 0.0f,         1.0f, 0.0f, 0.0f, //R //p0
		        5.0f, 0.0f, 0.0f,         1.0f, 0.0f, 0.0f, //R  //p1
		        //y
	            0.0f, 0.0f, 0.0f,         0.0f, 1.0f, 0.0f, //G  //p2
		        0.0f, 5.0f, 0.0f,         0.0f, 1.0f, 0.0f, //G  //p3
		        //z
	            0.0f, 0.0f, 0.0f,         0.0f, 0.0f, 1.0f,  //B //p4
		        0.0f, 0.0f, -5.0f,        0.0f, 0.0f, 1.0f,  //B  //p5

                //triangle
                0, 1.0f,0,     0.0f, 0.0f, 1.0f,  //B //p6
                1.0f,-1.0f,0,   0.0f, 0.0f, 1.0f, //p7
                -1.0f,-1.0f,0,  0.0f, 0.0f, 1.0f,//p8

                //ground 
                -3.0f, 0.0f, -3.0f,  1.0f,1.0f,1.0f,//whites  //p9
                 3.0f, 0.0f, -3.0f,  1.0f,1.0f,1.0f, // p10

                 3.0f, 0.0f,  3.0f,  1.0f,1.0f,1.0f, //p11
                 -3.0f, 0.0f,  3.0f ,  1.0f,1.0f,1.0f, //p12

                 //plane 
                 -3.0f, 0.0f, -3.0f, 1.0f,1.0f,1.0f,  //p13
                 3.0f, 0.0f, -3.0f,   1.0f,1.0f,1.0f, //p14
                 3.0f, 5.0f, -3.0f,    0,0,0, //p15
                 -3.0f, 5.0f, -3.0f,    0,0,0, //p16

                 //other plane
                 -3.0f, 0.0f, -3.0f,   1.0f,1.0f,1.0f,//p17
                 -3.0f, 0.0f,  3.0f,      1.0f,1.0f,1.0f,//p18
                 -3.0f, 5.0f,  3.0f,     0,0,0,//p19
                 -3.0f, 5.0f, -3.0f,     0,0,0,//p20

                 //roof
                 -3.0f, 5.0f, -3.0f ,1.0f,1.0f,1.0f, //p21
                 3.0f, 5.0f, -3.0f ,1.0f,1.0f,1.0f, //p22

                 3.0f, 5.0f,  3.0f ,1.0f,1.0f,1.0f, //p23
                 -3.0f, 5.0f,  3.0f , 1.0f,1.0f,1.0f,  //p24

                 //tv black outline
                -1.7f, 2.0f, -3.0f, 0.0f, 0.0f, 0.0f, //p25
                 1.7f, 2.0f, -3.0f ,0.0f, 0.0f, 0.0f, //p26

                  1.7f, 3.7f, -3.0f ,0.0f, 0.0f, 0.0f, //p27
                  -1.7f, 3.7f, -3.0f ,0.0f, 0.0f, 0.0f, //p28

                  //tv white fill
                  -1.4f, 2.1f, -2.99f , 1.0f, 1.0f, 1.0f, //p29
                  1.4f, 2.1f, -2.99f  , 1.0f, 1.0f, 1.0f, //p30
                  1.4f, 3.5f, -2.99f  , 1.0f, 1.0f, 1.0f,  //p31
                  -1.4f, 3.5f, -2.99f  , 1.0f, 1.0f, 1.0f, //p32


                  //carbet
                  -1.5f, 1.0f, -1.5f , 0.5f, 0.3f, 0.1f, //p33
                   1.5f, 1.0f, -1.5f  , 0.5f, 0.3f, 0.1f, //p34
                   -1.5f, 1.0f,  1.5f  , 0.5f, 0.3f, 0.1f, //p35

                    1.5f, 1.0f, -1.5f  , 0.5f, 0.3f, 0.1f, //p36
                    1.5f, 1.0f, 1.5f   , 0.5f, 0.3f, 0.1f, //p37
                    -1.5f, 1.0f, 1.5f   , 0.5f, 0.3f, 0.1f, //p38
                    //table 
                    -1.0f, 1.0f, -1.0f , 0.5f, 0.7f, 0.7f,//p39
                    1.0f, 1.0f, -1.0f   , 0.5f, 0.7f, 0.7f, //p40
                    1.0f, 1.0f, 1.0f    , 0.5f, 0.7f, 0.7f,//p41
                    -1.0f, 1.0f,  1.0f   , 0.5f, 0.7f, 0.7f, //p42


                    // legs for table 
                    -0.9f, 1.0f, -0.9f,   0.5f, 0.7f, 0.7f,//p43
                    -0.9f, 0.0f, -0.9f,   0.5f, 0.7f, 0.7f,//p44
                    
                    0.9f, 1.0f, -0.9f,   0.5f, 0.7f, 0.7f,//p45
                    0.9f, 0.0f, -0.9f,   0.5f, 0.7f, 0.7f,//p46

                    -0.9f, 1.0f, 0.9f,   0.5f, 0.7f, 0.7f,//p47
                    -0.9f, 0.0f, 0.9f,   0.5f, 0.7f, 0.7f,//p48

                    0.9f, 1.0f, 0.9f,   0.5f, 0.7f, 0.7f,//p49
                    0.9f, 0.0f, 0.9f,   0.5f, 0.7f, 0.7f,//p50


                   // Tablet on table 
                   -0.5f, 1.01f, -0.5f,    0.2f, 0.2f, 0.2f,//p51
                   0.5f, 1.01f, -0.5f,    0.2f, 0.2f, 0.2f,//p52
                  -0.5f, 1.01f,  0.5f,    0.2f, 0.2f, 0.2f,//p53
                   0.5f, 1.01f,  0.5f ,    0.2f, 0.2f, 0.2f,//p54

                   // Chair seat 
                   -0.5f, 1.0f, 1.2f,  0.5f, 0.7f, 0.7f, //p55 
                    0.5f, 1.0f, 1.2f,   0.5f, 0.7f, 0.7f, //p56 
                    0.5f, 1.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p57 
                    -0.5f, 1.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p58 

                   // Chair legs 
                    -0.5f, 1.0f, 1.2f,  0.5f, 0.7f, 0.7f, //p59 
                    -0.5f, 0.0f, 1.2f,  0.5f, 0.7f, 0.7f, //p60
                     0.5f, 1.0f, 1.2f,   0.5f, 0.7f, 0.7f, //p61 
                     0.5f, 0.0f, 1.2f,   0.5f, 0.7f, 0.7f, //p62
                    -0.5f, 1.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p63 
                    -0.5f, 0.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p64
                     0.5f, 1.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p65 
                     0.5f, 0.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p66

                   // Chair backrest 
                    -0.5f, 2.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p67 
                    0.5f, 2.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p68 
                    -0.5f, 1.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p69 
                    -0.5f, 2.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p70
                     0.5f, 1.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p71 
                     0.5f, 2.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p72
                    -0.5f, 2.0f, 2.2f,  0.5f, 0.7f, 0.7f, //p73
                     0.5f, 2.0f, 2.2f,   0.5f, 0.7f, 0.7f, //p74

                  // Triangle on the Tablet Surface
                     -0.2f, 1.02f, -0.2f, 0.8f, 0.2f, 0.2f, // p75
                      0.2f, 1.02f, -0.2f, 0.8f, 0.2f, 0.2f, // p76
                      0.0f, 1.04f, 0.0f, 0.8f, 0.2f, 0.2f, // p77


            
            }; // Triangle Center = (10, 7, -5)

            triangleCenter = new vec3(0, 0, 0);//not sure but almost its center of ground

            float[] xyzAxesVertices = {
		        //x
		        0.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f, //R
		        100.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f, //R
		        //y
	            0.0f, 0.0f, 0.0f, 0.0f, 1.0f, 0.0f, //G
		        0.0f, 100.0f, 0.0f, 0.0f, 1.0f, 0.0f, //G
		        //z
	            0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 1.0f,  //B
		        0.0f, 0.0f, -100.0f, 0.0f, 0.0f, 1.0f,  //B
            };
            float[] TVVertices =
{
               -1.4f, 2.1f, -2.99f , 10, 10, 10, 1,1, //p29
                  1.4f, 2.1f, -2.99f  ,  10, 10, 10, 0,1, //p30
                  1.4f, 3.5f, -2.99f  ,  10, 10, 10,  0,0,  //p31
                  -1.4f, 3.5f, -2.99f  ,  10, 10, 10 ,1,0 //p32

            };


            triangleBufferID = GPU.GenerateBuffer(triangleVertices);
            xyzAxesBufferID = GPU.GenerateBuffer(xyzAxesVertices);
            tvBufferID = GPU.GenerateBuffer(TVVertices);

            // View matrix 
            ViewMatrix = glm.lookAt(
                new vec3(3, 5, 5),// eye
                new vec3(0, 2, 0), // center
                new vec3(0, 1, 0)); // up
            // Model Matrix Initialization
            ModelMatrix = new mat4(1);

            //ProjectionMatrix = glm.perspective(FOV, Width / Height, Near, Far);
            ProjectionMatrix = glm.perspective(45, 4 / 3.0f, 0.1f, 100);

            // Our MVP matrix which is a multiplication of our 3 matrices 
            sh.UseShader();


            //Get a handle for our "MVP" uniform (the holder we created in the vertex shader)
            ShaderModelMatrixID = Gl.glGetUniformLocation(sh.ID, "modelMatrix");
            ShaderViewMatrixID = Gl.glGetUniformLocation(sh.ID, "viewMatrix");
            ShaderProjectionMatrixID = Gl.glGetUniformLocation(sh.ID, "projectionMatrix");

            Gl.glUniformMatrix4fv(ShaderViewMatrixID, 1, Gl.GL_FALSE, ViewMatrix.to_array());
            Gl.glUniformMatrix4fv(ShaderProjectionMatrixID, 1, Gl.GL_FALSE, ProjectionMatrix.to_array());

            timer.Start();
        }

        public void Draw()
        {
            sh.UseShader();
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT);

            #region XYZ axis
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, xyzAxesBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, new mat4(1).to_array()); // Identity

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            Gl.glDrawArrays(Gl.GL_LINES, 0, 6);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);

            #endregion

            #region Animated Triangle
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, triangleBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            //ground
            Gl.glDrawArrays(Gl.GL_TRIANGLE_FAN, 9, 4);
            //plan1
            Gl.glDrawArrays(Gl.GL_TRIANGLE_FAN, 13, 4);
            //plan2
            Gl.glDrawArrays(Gl.GL_TRIANGLE_FAN, 17, 4);

            //roof
            Gl.glDrawArrays(Gl.GL_QUADS, 21, 4);
            //tv
            Gl.glDrawArrays(Gl.GL_QUADS, 25, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 29, 4);
            //carbet GL_TRIANGLES
            Gl.glDrawArrays(Gl.GL_TRIANGLES, 33, 6);

            // table GL_LINE_LOOP
            Gl.glDrawArrays(Gl.GL_QUADS, 39, 4);
            // Then draw outline
            Gl.glDrawArrays(Gl.GL_LINE_LOOP, 39, 4);

            // legs GL_LINE_STRIP
            Gl.glDrawArrays(Gl.GL_LINES, 43, 8);

            //tablet
            Gl.glDrawArrays(Gl.GL_TRIANGLE_STRIP, 51, 4);



            Gl.glDrawArrays(Gl.GL_TRIANGLES, 75, 3);

            Gl.glDrawArrays(Gl.GL_QUADS, 55, 4);

            Gl.glDrawArrays(Gl.GL_LINES, 59, 8);

            Gl.glDrawArrays(Gl.GL_LINES, 67, 8);

            Gl.glDrawArrays(Gl.GL_POINTS, 55, 1);
            Gl.glDrawArrays(Gl.GL_POINTS, 56, 1);
            Gl.glDrawArrays(Gl.GL_POINTS, 57, 1);
            Gl.glDrawArrays(Gl.GL_POINTS, 58, 1);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);

            Gl.glDrawArrays(Gl.GL_QUADS, 12, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 16, 4);

            Gl.glDrawArrays(Gl.GL_QUADS, 20, 4);
            Gl.glDrawArrays(Gl.GL_TRIANGLES, 20, 4);





            //GL_TRIANGLE_FAN
            //GL_QUADS
            //GL_TRIANGLES
            //GL_LINES
            // GL_LINE_LOOP
            //GL_TRIANGLE_STRIP
            //GL_POINTS


            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            #endregion

            #region TV 


            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, tvBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());
            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(3 * sizeof(float)));
            Gl.glEnableVertexAttribArray(2);
            Gl.glVertexAttribPointer(2, 2, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(6 * sizeof(float)));

           

            TV.Bind();
            Gl.glDrawArrays(Gl.GL_QUADS, 0, 4);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            Gl.glDisableVertexAttribArray(2);


            #endregion

        }

        public void Update()
        {
            timer.Stop();
            var deltaTime = timer.ElapsedMilliseconds / 1000.0f;
            rotationAngle += deltaTime * rotationSpeed;

            List<mat4> transformations = new List<mat4>();
            transformations.Add(glm.translate(new mat4(1), -1 * triangleCenter));
            transformations.Add(glm.rotate(rotationAngle, new vec3(0, 1, 0)));
            transformations.Add(glm.translate(new mat4(1), triangleCenter));
            transformations.Add(glm.translate(new mat4(1), new vec3(translationX, translationY, translationZ)));

            ModelMatrix = MathHelper.MultiplyMatrices(transformations);

            timer.Reset();
            timer.Start();
        }

        public void CleanUp()
        {
            sh.DestroyShader();
        }
    }
}
