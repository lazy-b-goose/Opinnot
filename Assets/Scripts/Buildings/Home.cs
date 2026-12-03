using UnityEngine;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class Home : MonoBehaviour
{
    [System.Serializable]
    public class HexseHome
    {
        public int xy;
        public int Type;
        public string ppl;
    }

    [System.Serializable]
    public class DataHexsesHome
    {
        public List<HexseHome> hexses;
    }

    private DataHexsesHome data;

    

    void Start()
    {
        Vector2 a = gameObject.transform.position;

        int HomeXY = 1000000 + System.Math.Abs((int)a.x) * 100 + System.Math.Abs((int)a.y);
        string HomeXYst = HomeXY.ToString();

        JsonDownload();
        SaveHexs(HomeXY, "50");

        bool T;
        if ((a.x / 1) == 0)     // true если х не дробный
        {
            T = true;
        }
        else
        {
            T = false;
        }

        int n = FoundPpl(HomeXY).Length;                                        // n - длинна ppl дома 
        int pplHome = int.Parse(FoundPpl(HomeXY).Substring(n - 2, 2));          // количество безработных

        if(pplHome != 0){                                                       // если есть безработные
            SearchWork(HomeXY, T, pplHome, HomeXYst);                           // поиск работы
        }
        SaveToFile();
    }

    

    void SearchWork(int HomeXY, bool T, int pplHome, string HomeXYst){
        int[] RoadsI = new int[6];                                                          // первая клетка работы

        pplHome = SphereWork(HomeXY, T, pplHome, HomeXYst, -1, RoadsI, HomeXY);                               // поиск работы вокруг дома
        RoadsI = SphereRoad(HomeXY, T, HomeXYst, RoadsI);                                            // поиск дорог вокруг дома
        
        for(int i = 0; i < 6; i++)
        {
            if(RoadsI[i] != -1)
            {
                pplHome = SphereWork(RoadsI[i], T, pplHome, HomeXYst, i, RoadsI, HomeXY);
                //SphereRoad(i, T, HomeXYst, RoadsI);
            }
        }
    }
    int SphereWork(int HomeXY, bool T, int pplHome, string HomeXYst, int i, int[] RoadsI, int MainHomeXY){// есть ли вокруг рабочие здания
        if(pplHome != 0){
            pplHome = WorkHexs(HomeXY + 1, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 1, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
            pplHome = WorkHexs(HomeXY + 100, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 100, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
        }
        if(T && pplHome != 0){                                                  // х целый
            pplHome = WorkHexs(HomeXY + 99, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 101, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
        }
        if(!T && pplHome != 0){                                                 // x дробный
            pplHome = WorkHexs(HomeXY + 101, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 99, pplHome, HomeXYst, HomeXY, i, RoadsI, MainHomeXY);
        }
        return pplHome;
    }
    int WorkHexs(int WorkXY, int pplHome, string HomeXYst, int HomeXY, int i, int[] RoadsI, int MainHomeXY){// есть ли в гексе рабочие здания
        int a = Found(WorkXY) / 1000 % 10;                                          // тип здания
        if (a == 2 || a == 3 || a == 4 || a == 6)                                   // ищем здания работы
        {
            int WorkL = FoundPpl(WorkXY).Length;                                    // длина ppl работы
            string FpplWork = FoundPpl(WorkXY);                                     // ppl работы
            int pplWork = int.Parse(FpplWork.Substring(WorkL - 2, 2));              // кол-во вакансий

            int pplHomeAft;     // безработные после расчета
            int pplWorkAft;     // вакансии после расчета
            int pplHomeWort;    // сколько рабочих/вакансий "потрачено"
            if (pplHome >= pplWork)                                                 // если безработных больше чем вакансий
            {
                pplHomeAft = pplHome - pplWork;                                     // кол-во безработных уменьшается на кол-во вакансий
                pplWorkAft = 0;
                pplHomeWort = pplWork;
                pplHome -= pplWork;
            }
            else
            {
                pplWorkAft = pplWork - pplHome;                                     // кол-во вакансий уменьшается на кол-во безработных
                pplHomeAft = 0;
                pplHomeWort = pplHome;
                pplHome = 0;
            }

            bool N = true;
            int I = 0;
            for(int ii = 0; ii < WorkL / 9; ii++){                                  // проверяем БД работы на наличие нашего дома
                if(FpplWork.Substring(ii * 9, 9) == HomeXYst){                      // при нахождении запоминаем
                    N = false;  // в БД есть наш дом
                    I = ii;
                }
            }

            if(N){        // в БД нет нашего дом                                                   // добавляем в БД если не нашли
                FpplWork = HomeXYst + pplHomeWort.ToString() + FpplWork.Substring(0, WorkL - 2) + pplWorkAft.ToString();    
            }else{       // в БД есть наш дом                                                       // добавляем в БД сколько рабочих из этого дома
                FpplWork = FpplWork.Substring(0, I * 9 + 7)+ pplHomeWort.ToString() + FpplWork.Substring(I * 9 + 9, WorkL - (I * 9 + 7)) + pplWorkAft.ToString();
            }
            if(pplWorkAft == 0){FpplWork += '0';}                                   // чтобы было 00 а не 0
            
            SaveHexs(WorkXY, FpplWork);



            string FpplHome = FoundPpl(MainHomeXY);
            
            int HomeL = FoundPpl(MainHomeXY).Length;  
            string WorkXYst = WorkXY.ToString();
            for(int ii = 0; ii < HomeL / 9; ii++){                                      // проверяем БД работы на наличие нашего дома
                if(FpplHome.Substring(ii * 9, 9) == WorkXYst){                          // при нахождении запоминаем
                    N = false;  // в БД есть наш дом
                    I = ii;
                }
            }
            
            if(N){        // в БД нет нашего дом                                                            // добавляем в БД если не нашли
                FpplHome = WorkXYst + pplHomeWort.ToString() + FpplHome.Substring(0, HomeL - 2) + pplHomeAft.ToString(); 
            }else{       // в БД есть наш дом                                                               // добавляем в БД сколько рабочих на этом предприятии
                FpplHome = FpplHome.Substring(0, I * 9 + 7)+ pplHomeWort.ToString() + FpplHome.Substring(I * 9 + 9, HomeL - (I * 9 + 7)) + pplHomeAft.ToString();
            }
            if(pplHomeAft == 0){FpplHome += '0';}                                   // чтобы было 00 а не 0
            
            SaveHexs(MainHomeXY, FpplHome);
            
            if(i != -1)
            {
                RoadSave(HomeXYst, i, RoadsI);          // указываем дороге что она часть пути
            }
            Debug.Log(FoundPpl(MainHomeXY)); 
        }
        
        

        return pplHome;
    }
    int[] SphereRoad(int HomeXY, bool T, string HomeXYst, int[] RoadsI){// есть ли вокруг дороги
        RoadsI[0] = RoadHexs(HomeXY + 1);
        RoadsI[1] = RoadHexs(HomeXY - 1);
        RoadsI[2] = RoadHexs(HomeXY + 100);
        RoadsI[3] = RoadHexs(HomeXY - 100);
        if (T)
        {
            RoadsI[4] = RoadHexs(HomeXY + 99);                                             // х целый
            RoadsI[5] = RoadHexs(HomeXY - 101);
        }
        if (!T)
        {
            RoadsI[4] = RoadHexs(HomeXY + 101);                                            // x дробный
            RoadsI[5] = RoadHexs(HomeXY - 99);
        }
        return RoadsI;
    }
    int RoadHexs(int WorkXY){// есть ли в гексе дорога
        if (Found(WorkXY) / 10000 % 10 == 1)                // ищем здания работы
        {
            return WorkXY;
        }
        else
        {
            return -1;
        }
    }
    void RoadSave(string HomeXYst, int i, int[] RoadsI){// запись дома в дорогу
        string pplRoad = FoundPpl(RoadsI[i]);
        int n = pplRoad.Length;
        bool N = true;
        for(int ii = 0; ii < n / 7; ii++){                                     // проверяем БД дороги на наличие нашего дома
                if(pplRoad.Substring(ii * 7, 7) == HomeXYst){                   // при нахождении запоминаем
                    N = false;
                }
            }
        if (N)
        {
            pplRoad += HomeXYst;
            SaveHexs(RoadsI[i], pplRoad);
        }
    } 





    void JsonDownload() // загрузка json
    {
        string DataLocation = Path.Combine(Application.dataPath, "DataHexses.json");
        string json = File.ReadAllText(DataLocation);
        data = JsonConvert.DeserializeObject<DataHexsesHome>(json);
    }
    int Found(int xy) // загрузить Type
    {
        HexseHome hex = data.hexses.FirstOrDefault(h => h.xy == xy);

        if (hex == null)
        {
            return 0;
        }else{
            return hex.Type;
            }
        
    }
    string FoundPpl(int xy) // загрузить ppl 
    {
        HexseHome hex = data.hexses.FirstOrDefault(h => h.xy == xy);

        if (hex == null || string.IsNullOrEmpty(hex.ppl))
    {
        return "";
    }

        return hex.ppl;
    }
    public void SaveHexs(int xy, string newType) // сохранение ppl переменной
    {
        HexseHome hex = data.hexses.FirstOrDefault(h => h.xy == xy);

        if (hex == null)
        {
            hex = new HexseHome();
            hex.xy = xy;
            data.hexses.Add(hex);
        }

        hex.ppl = newType;
    }
    public void SaveToFile() // сохранение в json
    {
        string DataLocation = Path.Combine(Application.dataPath, "DataHexses.json");

        string json = JsonConvert.SerializeObject(data, Formatting.Indented);

        File.WriteAllText(DataLocation, json);
    }
}
