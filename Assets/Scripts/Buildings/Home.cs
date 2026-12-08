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
        SaveHexs(HomeXY, "10");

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
        int[] Roads = new int[1000000];                                                          // первая клетка дороги

        pplHome = SphereWork(HomeXY, T, pplHome, HomeXYst, -1, Roads, HomeXY);                  // поиск работы вокруг дома
        Roads = SphereRoad(HomeXY, T, Roads, 0);                                             // поиск дорог вокруг дома
        
        for(int i = 0; i < 6; i++)
        {
            if(Roads[i] != -1)
            {
                pplHome = SphereWork(Roads[i], T, pplHome, HomeXYst, i, Roads, HomeXY);
                Roads = SphereRoad(Roads[i], T, Roads, i);
                for(int u = 0; u < 6; u++)
                {
                    if(Roads[i*10 + u] != -1)
                    {
                        pplHome = SphereWork(Roads[i*10 + u], T, pplHome, HomeXYst, i*10 + u, Roads, HomeXY);
                        Roads = SphereRoad(Roads[i*10 + u], T, Roads, i*10 + u);
                        for(int y = 0; y < 6; y++)
                        {
                            if(Roads[i*100 + u*10 + y] != -1)
                            {
                                pplHome = SphereWork(Roads[i*100 + u*10 + y], T, pplHome, HomeXYst, i*100 + u*10 + y, Roads, HomeXY);
                                Roads = SphereRoad(Roads[i*100 + u*10 + y], T, Roads, i*100 + u*10 + y);
                                for(int t = 0; t < 6; t++)
                                {
                                    if(Roads[i*1000 + u*100 + y*10 + t] != -1)
                                    {
                                        pplHome = SphereWork(Roads[i*1000 + u*100 + y*10 + t], T, pplHome, HomeXYst, i*1000 + u*100 + y*10 + t, Roads, HomeXY);
                                        Roads = SphereRoad(Roads[i*1000 + u*100 + y*10 + t], T, Roads, i*1000 + u*100 + y*10 + t);
                                        for(int r = 0; r < 6; r++)
                                        {
                                            if(Roads[i*10000 + u*1000 + y*100 + t*10 + r] != -1)
                                            {
                                                pplHome = SphereWork(Roads[i*10000 + u*1000 + y*100 + t*10 + r], T, pplHome, HomeXYst, i*10000 + u*1000 + y*100 + t*10 + r, Roads, HomeXY);
                                                Roads = SphereRoad(Roads[i*10000 + u*1000 + y*100 + t*10 + r], T, Roads, i*10000 + u*1000 + y*100 + t*10 + r);
                                                for(int e = 0; e < 6; e++)
                                                {
                                                    if(Roads[i*100000 + u*10000 + y*1000 + t*100 + r*10 + e] != -1){
                                                        pplHome = SphereWork(Roads[i*100000 + u*10000 + y*1000 + t*100 + r*10 + e], T, pplHome, HomeXYst, i*100000 + u*10000 + y*1000 + t*100 + r*10 + e, Roads, HomeXY);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    int SphereWork(int HomeXY, bool T, int pplHome, string HomeXYst, int i, int[] Roads, int MainHomeXY){// есть ли вокруг рабочие здания
        if(pplHome != 0){
            pplHome = WorkHexs(HomeXY + 1, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 1, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
            pplHome = WorkHexs(HomeXY + 100, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 100, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
        }
        if(T && pplHome != 0){                                                  // х целый
            pplHome = WorkHexs(HomeXY + 99, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 101, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
        }
        if(!T && pplHome != 0){                                                 // x дробный
            pplHome = WorkHexs(HomeXY + 101, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
            pplHome = WorkHexs(HomeXY - 99, pplHome, HomeXYst, HomeXY, i, Roads, MainHomeXY);
        }
        return pplHome;
    }
    int WorkHexs(int WorkXY, int pplHome, string HomeXYst, int HomeXY, int i, int[] Roads, int MainHomeXY){// есть ли в гексе рабочие здания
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
                RoadSave(HomeXYst, i, Roads);          // указываем дороге что она часть пути
            }
        }
        
        

        return pplHome;
    }
    void RoadSave(string HomeXYst, int i, int[] Roads){// запись дома в дорогу
        for(int b = i.ToString().Length; b > 0; b--){
            string pplRoad = FoundPpl(Roads[i]);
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
                SaveHexs(Roads[i], pplRoad);
            }
        }
    } 



    int[] SphereRoad(int HomeXY, bool T, int[] Roads, int i){// есть ли вокруг дороги
        Roads[i*10 + 0] = RoadHexs(HomeXY + 1);
        Roads[i*10 + 1] = RoadHexs(HomeXY - 1);
        Roads[i*10 + 2] = RoadHexs(HomeXY + 100);
        Roads[i*10 + 3] = RoadHexs(HomeXY - 100);
        if (T)
        {
            Roads[i*10 + 4] = RoadHexs(HomeXY + 99);                                             // х целый
            Roads[i*10 + 5] = RoadHexs(HomeXY - 101);
        }
        if (!T)
        {
            Roads[i*10 + 4] = RoadHexs(HomeXY + 101);                                            // x дробный
            Roads[i*10 + 5] = RoadHexs(HomeXY - 99);
        }

        return Roads;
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
