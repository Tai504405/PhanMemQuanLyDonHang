using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyOrderTrackingApp.Business
{
    public class TheLoai_BUS
    {
        TheLoai_DAL DAL = new TheLoai_DAL();
        List<TheLoai> List;
        public List<TheLoai> GetList()
        {
            List = DAL.list();
            return List;
        }

        public bool Add(TheLoai tl)
        {

            return DAL.Add(tl);


        }
        public bool Detele(string id)
        {
            return DAL.Delete(id);

        }

        public bool Update(TheLoai tl)
        {
            return DAL.Update(tl);

        }
    }
}
