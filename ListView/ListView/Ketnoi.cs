using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiThucHanhCoSoDuLieu
{
    public class ketnoi
    {
        public SqlConnection conn;
        public SqlCommand cmd;
        public SqlDataAdapter da;
        public string ChuoiKetNoi = @"Data Source=  .\SQLEXPRESS; Initial Catalog=QuanlyNV;Integrated Security=True";
        public void open()
        {
            conn = new SqlConnection(ChuoiKetNoi);
            conn.Open();
        }
        public void close()
        {
            conn.Close();
        }
        public DataTable LayDuLieu(string sql)
        {
            cmd = new SqlCommand(sql, conn);
            da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void xuly(string sql)
        {
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}