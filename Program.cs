namespace list_2
{
    internal class Program
    {
        static int mode(List<int> list)
        {
            int result = 0, l = 0;
            List<int> result_list = new List<int>(), j = new List<int>();
            foreach (int i in list)
            {
                if (list.LastIndexOf(i) == -1)
                {
                    result_list.Add(i);
                    j.Add(i);

                }
            }
            foreach (int i in list)
            {
                result_list[result_list.LastIndexOf(i)]++;
            }
            foreach (int i in result_list)
            {
                result_list[l] -= j[l];

            }
            foreach (int i in result_list)
            {
                if (i > result)
                {
                    result = i;
                }
            }
            return result;
        }
        static List<int> Caesar(List<int> list)
        {
            int placeholder = 0, index = 0;
            for (int i = 0; i < list.Count; i++)
            {
                index = list.LastIndexOf(i);
                placeholder = i;
                list.RemoveAt(index);
                if (index + 2 > list.Count)
                {
                    list.Insert(index + 2 - list.Count, placeholder);
                }
                list.Insert(index + 2, placeholder);
            }
            return list;
        }
        static void Main(string[] args)
        {

        }
    }
}
}
