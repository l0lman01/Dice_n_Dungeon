using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MapMaker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject mapStart;
    public int startPosX = -1;
    public int startPosY = -1;
    public GameObject mapEnd;
    public int endPosX = -1;
    public int endPosY = -1;

    public GameObject mapStartModule;
    public GameObject mapEndModule;
    public List<GameObject> mapModules = new();
    public List<GameObject> mapBackgroundModules = new();

    //private MatriceMap mapMatrice;

    public int spacing = 1;
    public int length = -1;
    public int width = -1;

    void Start()
    {
        /*
         * Nomenclature Rules:
         * Sart = 1
         * End = 2
         * Keyrooms = 3
         * Rooms = 4
         */

        InsertCheck();

        MatriceMap mapMatrice = new(width, length);
        mapMatrice.DebugMap();
        //Establish Start
        mapMatrice.GetModule(startPosX, startPosY).classification = 1;
        //Establish End
        mapMatrice.GetModule(endPosX, endPosY).classification = 2;

        mapMatrice.DebugMap();
        
        //Generate keyrooms
        List<Module> keyRooms = new();
        for (int i = 0; i < (width * length) / 5; i++)
        {
            Module module = new();
            module.position.X = Random.Range(0, width);
            module.position.Y = Random.Range(0, length);
            while ((module.position.X == startPosX && module.position.Y == startPosY)
                || (module.position.X == endPosX && module.position.Y == endPosY)
                || keyRooms.Contains(module))
            {
                module.position.X = Random.Range(0, width);
                module.position.Y = Random.Range(0, length);
            }
            //keyRooms.Add(module);
            mapMatrice.GetModule(module.position.X, module.position.Y).classification = 3;
        }
        mapMatrice.DebugMap();


        MapCreation(mapMatrice);
        //Add Nomenclature
    }

    void InsertCheck()
    {
        if (startPosX < 0)
        {
            startPosX = Random.Range(0, width - 1);
        }
        if (startPosY < 0)
        {
            startPosY = 0;
        }
        if (endPosX < 0)
        {
            endPosX = Random.Range(0, width - 1);
        }
        if (endPosY < 0)
        {
            endPosY = length - 1;
        }

        if(length < 1)
        {
            length = 2;
        }
        if (width < 0)
        {
            width = 1;
        }

        if(spacing < 1)
        {
            spacing = 1;
        }
    }

    void MapCreation(MatriceMap mapMatrice)
    {
        int cordX = 0;
        int cordY = 0;

        foreach (List<Module> line in mapMatrice.modulesMatrice)
        {
            foreach (Module module in line)
            {
                switch (module.classification)
                {
                    //Start
                    case 1:
                        Instantiate(mapStart, new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //End
                    case 2:
                        Instantiate(mapEnd, new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //Keyroom
                    case 3:
                        Instantiate(mapModules[Random.Range(0, mapModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //Room
                    case 4:
                        Instantiate(mapModules[Random.Range(0, mapModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //Void
                    case 255:
                        if (mapBackgroundModules.Count > 0)
                        {
                            Instantiate(mapBackgroundModules[Random.Range(0, mapBackgroundModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        }
                        else
                        {
                            Instantiate(mapModules[4], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        }
                        break;
                    default:
                        break;
                }
                ++cordY;
            }
            ++cordX;
            cordY = 0;
        }
    }

    public class MatriceMap
    {
        //public int seed
        public List<List<Module>> modulesMatrice = new();

        public MatriceMap(int width, int length)
        {
            int id = 0;

            for (int i = 0; i < width; i++)
            {
                List<Module> temp = new();
                
                for (int j = 0; j < length; j++)
                {
                    Module temp2 = new();
                    temp2.id = id;
                    temp2.classification = 255;
                    temp2.position = new(i,j);
                    temp.Add(temp2);
                    ++id;
                }
                modulesMatrice.Add(temp);
            }
        }

        public Module GetModule(int X, int Y)
        {
            List<Module> temp = modulesMatrice[X];
            return temp[Y];
        }

        public void AddToPosition(MatricePos position, int nomemclature)
        {
            modulesMatrice[position.X][position.Y].classification = nomemclature;
        }

        public void DebugMap()
        {
            string msg = "";
            
            foreach (List<Module> line in modulesMatrice)
            {
                foreach(Module module in line)
                {
                    msg+="|";
                    msg+=module.classification.ToString();
                }
                msg+="|\n";
            }
            print(msg);
        }
    }
    public class Module
    {
        public int id;
        public int classification = -1;
        public MatricePos position = new(0,0);
        public GameObject mapModule;

        //public neighborNomenclature

    }

    public class MatricePos
    {
        public int X { get; set; }
        public int Y { get; set; }

        public MatricePos(int X, int Y)
        {
            this.X = X;
            this.Y = Y;
        }
    }
}
