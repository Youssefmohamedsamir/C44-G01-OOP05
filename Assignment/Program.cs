using Assignment.Binding;
using Demo;
using Demo.Built_in_interfaces;
using Demo.Interface_Example2;
using Demo.internal_interface;
using Type = Demo.Type;

namespace Demo
{
    internal class Program
    {
        //private static object 

        //public static void Print(ISeriese? message)
        //{
        //    if (message is not null)
        //    {
        //        for (int i = 1; i <= 5; i++)
        //        {
        //            Console.WriteLine($"{message.Current}");
        //            message.GetNext();
        //        }
        //        message.Reset();
        //    }
        //    else
        //    {
        //        return;
        //    }
        //}

        static void Main(string[] args)
        {
            #region Binding
            //Type_A type_A = new Type_B(2, 3);

            //type_A.A = 10;
            //type_A.B = 20; //Invalid

            //type_A.myFun01(); //static Binding
            //                  // Type A

            //type_A.myFun02(); //dynamic Binding
            // based on Object Type
            // override method


            //Type_A typeRef = new Type_C(1, 2, 3);//TypeA indirect Parent  Binding

            //typeRef.A = 10;
            ////typeRef.B = 20; // Invalid
            ////typeRef.C = 50; // Invalid

            //typeRef.myFun01(); // Type A
            //typeRef.myFun02(); //Type_C

            //Type_B typeRefB = new Type_C(4, 5, 6);

            //typeRefB.A = 10;
            //typeRefB.B = 20;
            ////typeRefB.C = 30; //invalid

            //typeRefB.myFun01(); // Type B Based on Reference Static Binding
            //typeRefB.myFun02(); // Type_C Based on Object Type Dynamic Binding

            //Type_A TD = new Type_D(1, 2, 3, 4); //indirect Parent

            //TD.myFun01(); // Type A Based on Reference Static Binding
            //TD.myFun02(); //Type_C beacause of Object Type Dynamic Binding

            //Type_B type_BRef = new Type_D(1, 2, 3, 4);

            //type_BRef.myFun01(); //Type B Based on Reference Static Binding
            //type_BRef.myFun02(); //Type_C 

            //Type_A type_ARef = new Type_E(1, 2, 3, 4, 5);// indirect Parent Reference
            //Type_B type_BRef = new Type_E(1, 2, 3, 4, 5); //indirect Parent Reference
            //Type_C type_CRef = new Type_E(1, 2, 3, 4, 5); //indirect Parent Reference
            //Type_D type_DRef = new Type_E(1, 2, 3, 4, 5); //Direct Parent



            //type_ARef.myFun02(); //Type C
            //type_BRef.myFun02(); //Type C
            //type_CRef.myFun02(); //Type C
            //type_DRef.myFun02(); //Type E

            #endregion


            #region Interface

            //IType refType;

            //Declar For Referance From type 'IType'
            //CLR Will Alocate 4 Byte in Heap Memory
            // 'refType' Can Refer To An Object From Any Type That Implement Interface 'IType'
            //refType = new IType(); // Invalid

            //refType = new Type();
            //refType.MyProperty = 10;
            //refType.MyMethod();
            //refType.MyDefaultMethod();

            //Type typeobj = new Type();

            //typeobj.MyProperty = 50;
            //typeobj.MyMethod();
            //typeobj.MyDefaultMethod(); //invalid



            #endregion


            #region Example 1

            //TypeA TY = new TypeA();

            //Print(TY);

            //TypeB TB = new TypeB();
            //Print(TB);



            #endregion


            #region Example 2

            //Car carobj = new Car();
            //carobj.Forward();
            //carobj.Backward();
            //carobj.Left();
            //carobj.Right();

            //Airplan airplanobj = new Airplan();
            //airplanobj.Speed = 200;
            ////Implimented implicitly only
            //airplanobj.Forword(); //invalid {Implemented Explicitly}

            // IMoveOnAir moveOnAir = new Airplan()

            // //moveOnAir.speed(); //invalid
            // //moveOnAir.Forward();//Implimented implicitly only
            // //moveOnAir.Backward();
            // //moveOnAir.Left();
            // //moveOnAir.Right();

            //IMoveOnGround moveOn = new Airplan();
            // moveOn.Backward();
            // moveOn.Forward();// i
            // moveOn.Left();
            // moveOn.Right();













            #endregion


            #region Shallow Copy And Deep Copy

            #region Array Of Value Type
            //int[] Arr01 = new int[] { 1, 2, 3 };

            //int[] Arr02 = new int[3];

            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            //Arr02 = Arr01;//Shallow Copy
            ////Copy Value Of Arr01 To Arr02
            //// Address
            //// Copy Happend In Stack
            ////[Arr01 , Arr02 ] => Has Same Value [Address]
            //// [Arr01 , Arr02] => Refer To The Same Object
            //Console.WriteLine("After Shallow Copy");
            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            //Arr01[0] = 100;
            //Console.WriteLine(Arr01[0]);//100
            //Console.WriteLine(Arr02[0]);//100


            #region Deep Copy

            //Arr02 = (int[]) Arr01.Clone();//Deep Copy
            ////Happened In Heap
            ////Clone Create New ObjectWith Different And New Identety and REtern it
            ////New Object Will Have Same Object State[Data] Of Caller
            //Console.WriteLine("After Deep Copy");
            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            //Arr01[0] = 100;

            //Console.WriteLine(Arr01);
            //Console.WriteLine(Arr02);


            #endregion



            #endregion


            #region Array Of Reference Type

            //Immutable [string]

            #region Immutable
            //string [] Arr01 = new string[] { "A", "B" };//{RefString 01 , RefString02}
            //string[] Arr02 = new string[2];// {Null , Null}

            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            #region Shallow Copy [Copy Identity]
            //Arr02 = Arr01; //Shallow Copy
            //// COPY vALUE OF Arr01 TO Arr02
            //// Copy Happened In Stack
            ////Arr01 && Arr02 => Has Same Object Identity [Address]
            //Console.WriteLine("After Shallow Copy");
            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            //Console.WriteLine(Arr02[0]);
            //Console.WriteLine(Arr02[0]);

            //Arr01[0] = 'Z';
            //Console.WriteLine("After Changing");
            //Console.WriteLine(Arr02[0]); // Z
            //Console.WriteLine(Arr02[0]); //Z



            #endregion

            #region Deep Copy
            //Arr02 = (string[]) Arr01.Clone();// Deep Copy
            //Create New Object With Different And New Identity With Same Data
            //Copy in Heap
            //Return it
            //[Arr01 , Arr02] //Refer tO Deffrent Objects
            //Console.WriteLine("After Deep Copy");
            //Console.WriteLine(Arr01.GetHashCode());
            //Console.WriteLine(Arr02.GetHashCode());

            //Console.WriteLine(Arr01[0]);
            //Console.WriteLine(Arr02[0]);

            //Arr01[0] = "Z";

            //Console.WriteLine(Arr01[0]);
            //Console.WriteLine(Arr02[0]);


            #endregion


            #endregion

            //Mutable [string Builder] Get only





            #endregion



            #region Mutable Referance Type
            //StringBuilder[] Names01 = [new StringBuilder("Omar")];
            //StringBuilder[] Names02 = new StringBuilder[1];

            //Console.WriteLine($"Hash of => Names01 is {Names01.GetHashCode()}");
            //Console.WriteLine($"Hash of => Names02 is {Names02.GetHashCode()}");

            #region Shallow Copy
            //Names02 = Names01;//Shallow Copy
            ////Names02[0] = Names01[0];=> Refer The Same Object
            ////Copy Of Address
            //Console.WriteLine("After Shallow Copy");
            //Console.WriteLine($"Hash of => Names01 is {Names01.GetHashCode()}");
            //Console.WriteLine($"Hash of => Names02 is {Names02.GetHashCode()}");

            //Console.WriteLine($"Names of => Names01 is {Names01[0]}");
            //Console.WriteLine($"Names of => Names02 is {Names02[0]}");


            #endregion


            #region Deep Copy
            //Names01 = (StringBuilder[]) Names02.Clone();//Deep Copy
            ////Create New Object With Diffrent And New Identity With The Same Object State Of Caller 'Names02'
            //Console.WriteLine("After Deep Copy");

            //Console.WriteLine($"Hash of => Names01 is {Names01.GetHashCode()}");
            //Console.WriteLine($"Hash of => Names01 is {Names02.GetHashCode()}");

            //Console.WriteLine(Names01[0]);
            //Console.WriteLine(Names02[0]);


            #endregion


            #endregion

            #endregion


            #region IClonable
            //Employee Em01 = new Employee() { Id = 10, Name = "Youssef", Salary = 50000 };
            //Employee Em02 = new Employee() { Id = 20, Name = "Eman", Salary = 5000 };

            //Console.WriteLine($"{Em01.GetHashCode()}");
            //Console.WriteLine($"{Em02.GetHashCode()}");

            //Em02 = (Employee)Em01.Clone();

            //Console.WriteLine($"{Em01.GetHashCode()}");
            //Console.WriteLine($"{Em02.GetHashCode()}");

            ////2nd Way

            //Em02 = new Employee()
            //{
            //    Id = Em01.Id,
            //    Name = Em01.Name,
            //    Salary = Em01.Salary
            //};

            #endregion


            #region IComparable


            //int[] Numbers = { 4, 5, 6  , 7};

            //Array.Sort(Numbers);

            //foreach (var item in Numbers)
            //{
            //    Console.WriteLine(item);

            //}
            //Employee[] employee =
            //  {
            // new Employee () {Id = 20 , Name = "Youssef" , Salary = 50000 },
            // new Employee () {Id = 15 , Name = "Ahmed" , Salary = 9000 },
            // new Employee () {Id = 80 , Name = "Ali" , Salary = 40000 },
            // new Employee () {Id = 10 , Name = "Omar" , Salary = 6000 },

            //};

            //Array.Sort(employee);// Sorting Employees Based On Salary In Ascending Order
            //Array.Reverse(employee);
            //foreach (var item in employee)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion







        }

    }
    }

  
}
