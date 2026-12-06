using UnityEngine;
using System.Collections.Generic;

public class MapMaker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject mapStart;
    public int startPosX = -1;
    public int startPosY = -1;
    public GameObject mapEnd;
    public int endPosX = -1;
    public int endPosY = -1;

    public List<GameObject> mapModules = new();
    public int keyModuleAmount = -1;
    public List<GameObject> KeyModules = new();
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
        //mapMatrice.DebugMap();
        //Establish Start
        mapMatrice.GetModule(startPosX, startPosY).classification = 1;
        //Establish End
        mapMatrice.GetModule(endPosX, endPosY).classification = 2;

        //mapMatrice.DebugMap();
        
        //Generate keyrooms
        List<Module> keyRooms = new();
        keyModuleAmount = Mathf.Min(keyModuleAmount, width * length - 2); // Fix: more key rooms than free cells looped forever
        for (int i = 0; i < keyModuleAmount; i++)
        {
            Module module = new();
            module.position.X = Random.Range(0, width);
            module.position.Y = Random.Range(0, length);
            while ((module.position.X == startPosX && module.position.Y == startPosY)
                || (module.position.X == endPosX && module.position.Y == endPosY)
                || keyRooms.Exists(k => k.position.X == module.position.X && k.position.Y == module.position.Y)) // Fix: Contains compared references, so duplicates passed
            {
                module.position.X = Random.Range(0, width);
                module.position.Y = Random.Range(0, length);
            }
            //keyRooms.Add(module);
            mapMatrice.GetModule(module.position.X, module.position.Y).classification = 3;
            keyRooms.Add(module);
        }
        mapMatrice.DebugMap();

        //Add Connecting Rooms
        List<Module> mainPath = new();
        mainPath.Add(mapMatrice.GetModule(startPosX, startPosY));
        if(keyRooms.Count > 0)
        {
            for(int i = 0; i < keyRooms.Count / 3; i++)
            {
                //int rand = Random.Range(0, keyRooms.Count);
                mainPath.Add(keyRooms[i]);
            }
        }
        mainPath.Add(mapMatrice.GetModule(endPosX, endPosY));

        for (int i = 0; i < mainPath.Count - 1; i++)
        {
            MakePath(mapMatrice, mainPath[i], mainPath[i+1]);
        }
        /*foreach (Module module in mainPath)
        {
            keyRooms.Remove(module);
        }*/
        for (int i = 0; i < keyRooms.Count; i++)
        {
            MakePath(mapMatrice, keyRooms[i], mainPath[Random.Range(0, mainPath.Count)]);
        }
        //mapMatrice.DebugMap();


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
        if (width < 1) // Fix: width 0 crashed (empty grid)
        {
            width = 1;
        }

        if(spacing < 1)
        {
            spacing = 1;
        }

        if(keyModuleAmount < 0)
        {
            keyModuleAmount = 0;
        }
    }

    void MakePath(MatriceMap matriceMap, Module m1, Module m2)
    {
        MatricePos currentCoord = new(m1.position.X, m1.position.Y); // Fix: walking m1.position itself moved the module (key rooms ended up disconnected)

        //string Xpos = "Unchanged";
        //string Ypos = "Unchanged";
        //print(m1.position.X + " " + m1.position.Y);
        //print(m2.position.X + " " + m2.position.Y);

        bool searching = true;
        int safety = 0;
        while (searching)
        {
            if((currentCoord.X == m2.position.X && currentCoord.Y == m2.position.Y) || safety > 100) // Fix: == compared references
            {
                searching = false;
            }
            ++safety;
            int diffX = currentCoord.X - m2.position.X;
            int diffY = currentCoord.Y - m2.position.Y;

            //if (diffX > 0) Xpos = "Minus";
            //if (diffX < 0) Xpos = "Plus";
            //if (diffY > 0) Ypos = "Minus";
            //if (diffY < 0) Ypos = "Plus";

            if (diffX < 0) ++currentCoord.X;
            else if(diffX > 0) --currentCoord.X;
            if (diffY < 0) ++currentCoord.Y;
            else if (diffY > 0) --currentCoord.Y;
            
            if (diffX != 0 && diffY != 0)
            {
                int coinFlip = Random.Range(0, 2);
                //print(coinFlip);

                if (diffX < 0 && diffY < 0)
                {
                    if (coinFlip == 0) --currentCoord.X;
                    else --currentCoord.Y;
                }
                if (diffX > 0 && diffY < 0)
                {
                    if (coinFlip == 0) ++currentCoord.X;
                    else --currentCoord.Y;
                }
                if (diffX < 0 && diffY > 0)
                {
                    if (coinFlip == 0) --currentCoord.X;
                    else ++currentCoord.Y;
                }
                if (diffX > 0 && diffY > 0)
                {
                    if (coinFlip == 0) ++currentCoord.X;
                    else ++currentCoord.Y;
                }
            }

            if (matriceMap.GetModule(currentCoord.X, currentCoord.Y).classification == 255)
            {
                matriceMap.GetModule(currentCoord.X, currentCoord.Y).classification = 4;
            }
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
                        if (KeyModules.Count > 0) // Fix: Range(0, Count - 1) skipped the last prefab and crashed when empty
                            Instantiate(KeyModules[Random.Range(0, KeyModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //Room
                    case 4:
                        if (mapModules.Count > 0) // Fix: same as key rooms
                            Instantiate(mapModules[Random.Range(0, mapModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        break;
                    //Void
                    case 255:
                        if (mapBackgroundModules.Count > 0)
                        {
                            Instantiate(mapBackgroundModules[Random.Range(0, mapBackgroundModules.Count)], new Vector3(cordX * spacing, 0, cordY * spacing), transform.rotation);
                        }
                        // Fix: the fallback used mapModules[4], which crashed with fewer than 5 modules: leave the cell empty instead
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
