using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST
{
    internal class Tree
    {
        public Node? root = null;

        public Tree()
        {

        }

        public void Add(int nowaWartosc)
        {
            if (root == null)
            {
                root = new Node(nowaWartosc);
            }
            else
            {
                DodajRekurencyjnie(root, nowaWartosc);
            }
        }

        private void DodajRekurencyjnie(Node aktualnyWezel, int nowaWartosc)
        {
            if (nowaWartosc < aktualnyWezel.value)
            {
                if (aktualnyWezel.left == null)
                {
                    aktualnyWezel.left = new Node(nowaWartosc);
                    aktualnyWezel.left.parent = aktualnyWezel;
                }
                else
                {
                    DodajRekurencyjnie(aktualnyWezel.left, nowaWartosc);
                }
            }

            else
            {
                if (aktualnyWezel.right == null)
                {
                    aktualnyWezel.right = new Node(nowaWartosc);
                    aktualnyWezel.right.parent = aktualnyWezel;
                }
                else
                {
                    DodajRekurencyjnie(aktualnyWezel.right, nowaWartosc);
                }
            }
        }

        public List<int> InOrder()
        {
            List<int> wynik = new List<int>();
            InOrderRekurencyjnie(root, wynik);
            return wynik;
        }

        private void InOrderRekurencyjnie(Node? aktualnyWezel, List<int> wynik)
        {
            if (aktualnyWezel == null) return;
            InOrderRekurencyjnie(aktualnyWezel.left, wynik);
            wynik.Add(aktualnyWezel.value);
            InOrderRekurencyjnie(aktualnyWezel.right, wynik);
        }

        public List<int> PreOrder()
        {
            List<int> wynik = new List<int>();
            PreOrderRekurencyjnie(root, wynik);
            return wynik;
        }

        private void PreOrderRekurencyjnie(Node? aktualnyWezel, List<int> wynik)
        {
            if (aktualnyWezel == null) return;
            wynik.Add(aktualnyWezel.value);
            PreOrderRekurencyjnie(aktualnyWezel.left, wynik);
            PreOrderRekurencyjnie(aktualnyWezel.right, wynik);
        }

        public List<int> PostOrder()
        {
            List<int> wynik = new List<int>();
            PostOrderRekurencyjnie(root, wynik);
            return wynik;
        }

        private void PostOrderRekurencyjnie(Node? aktualnyWezel, List<int> wynik)
        {
            if (aktualnyWezel == null) return;
            PostOrderRekurencyjnie(aktualnyWezel.left, wynik);
            PostOrderRekurencyjnie(aktualnyWezel.right, wynik);
            wynik.Add(aktualnyWezel.value);
        }

        public List<int>LevelOrder()
        {
            List<int> wynik = new List<int>();
            if (root == null) return wynik;
            Queue<Node>kolejka = new Queue<Node>();
            kolejka.Enqueue(root);

            while(kolejka.Count > 0)
            {
                Node aktualnyWezel = kolejka.Dequeue();
                wynik.Add(aktualnyWezel.value);
                if(aktualnyWezel.left != null)
                {
                    kolejka.Enqueue(aktualnyWezel.left);
                }
                if(aktualnyWezel.right != null)
                {
                    kolejka.Enqueue(aktualnyWezel.right);
                }
            }
            return wynik;
        }

        public List<int>ZigZag()
        {
            List<int> wynik = new List<int>();
            if (root == null) return wynik;
            Queue<Node>kolejka = new Queue<Node>();
            kolejka.Enqueue(root);
            bool lewoDoPrawo = true;

            while(kolejka.Count > 0)
            {
                List<int> poziom = new List<int>();
                int ileNaPoziomie = kolejka.Count;
                for (int i = 0; i < ileNaPoziomie; i++)
                {
                    Node aktualnyWezel = kolejka.Dequeue();
                    poziom.Add(aktualnyWezel.value);
                    if(aktualnyWezel.left != null)
                    {
                        kolejka.Enqueue(aktualnyWezel.left);
                    }
                    if(aktualnyWezel.right != null)
                    {
                        kolejka.Enqueue(aktualnyWezel.right);
                    }
                }
                if(!lewoDoPrawo) poziom.Reverse();
                wynik.AddRange(poziom);
                lewoDoPrawo = !lewoDoPrawo;
            }
            return wynik;
        }

        public void Remove(int wartosc)
        {
            root = UsunRekurencyjnie(root, wartosc);
        }

        private Node? UsunRekurencyjnie(Node?aktualnyWezel, int wartosc)
        {
            if (aktualnyWezel == null) return null;

            if(wartosc < aktualnyWezel.value)
            {
                aktualnyWezel.left = UsunRekurencyjnie(aktualnyWezel.left, wartosc);
                if(aktualnyWezel.left != null)
                {
                    aktualnyWezel.left.parent = aktualnyWezel;
                }
            }
            else if(wartosc > aktualnyWezel.value)
            {
                aktualnyWezel.right = UsunRekurencyjnie(aktualnyWezel.right, wartosc);
                if(aktualnyWezel.right != null)
                {
                    aktualnyWezel.right.parent = aktualnyWezel;
                }
            }
            else
            {
                if(aktualnyWezel.right == null)
                {
                    if(aktualnyWezel.left != null)
                    {
                        aktualnyWezel.left.parent = aktualnyWezel.parent;
                    }
                    return aktualnyWezel.left;
                }
                if (aktualnyWezel.left == null)
                {
                    if (aktualnyWezel.right != null)
                    {
                        aktualnyWezel.right.parent = aktualnyWezel.parent;
                    }
                    return aktualnyWezel.right;
                }

                Node nastepnik = ZnajdzMinimum(aktualnyWezel.right);
                aktualnyWezel.value = nastepnik.value;
                aktualnyWezel.right = UsunRekurencyjnie(aktualnyWezel.right, nastepnik.value);
                if(aktualnyWezel.right != null)
                {
                    aktualnyWezel.right.parent = aktualnyWezel;
                }

            }
            return aktualnyWezel;
        }

        private Node ZnajdzMinimum(Node aktualnyWezel)
        {
            while(aktualnyWezel.left != null)
            {
                aktualnyWezel = aktualnyWezel.left;
            }
            return aktualnyWezel;
        }
        public Node? FindNodeWithID(int id)
        {
            return nodeIDSearch(this.root, id);
        }

        private Node? nodeIDSearch(Node? node, int id)
        {
            if (node == null)
                return null;

            if (node.GetUID() == id)
                return node;

            Node? l = nodeIDSearch(node.left, id);
            if (l != null)
                return l;
            return nodeIDSearch(node.right, id);
        }
    }
}
