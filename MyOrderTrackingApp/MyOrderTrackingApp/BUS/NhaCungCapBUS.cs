using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyOrderTrackingApp.Business
{
    public class NhaCungCapBUS
    {
        NhacungcapDAL DAL = new NhacungcapDAL();
        List<NhaCungCap> List;
        public List<NhaCungCap> GetList()
        {
            List = DAL.list();
            return List;
        }

        public bool Add(NhaCungCap ncc)
        {

            return DAL.Add(ncc);


        }
        public bool Detele(int id)
        {
            return DAL.Delete(id);

        }

        public bool Update(NhaCungCap nccNew)
        {
            return DAL.Update(nccNew);

        }

    }
}
