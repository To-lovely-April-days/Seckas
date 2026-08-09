using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace IntegratedSolutionsNet60.UI.WPF.Extensions.Generics
{
    public abstract class CollectionOfTExtensionBase<CollectionType> : MarkupExtension where CollectionType : class
    {
        public CollectionOfTExtensionBase(Type typeArgument)
        {
            this._typeArgument = typeArgument;
        }


        public CollectionOfTExtensionBase() : this(typeof(object))
        {
        }


        public CollectionType Items
        {
            get
            {
                if (this._items == null)
                {
                    Type collectionType = this.GetCollectionType(this.TypeArgument);
                    this._items = (Activator.CreateInstance(collectionType) as CollectionType);
                }
                return this._items;
            }
        }


        public Type TypeArgument
        {
            get
            {
                return this._typeArgument;
            }
            set
            {
                this._typeArgument = value;
                if (this._items != null)
                {
                    object oldItems = this._items;
                    this._items = default(CollectionType);
                    this.CopyItems(oldItems);
                }
            }
        }


        protected virtual void CopyItems(object oldItems)
        {
            IList list = oldItems as IList;
            IList list2 = this.Items as IList;
            for (int i = 0; i < list.Count; i++)
            {
                list2.Add(list[i]);
            }
        }


        protected abstract Type GetCollectionType(Type typeArgument);


        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this._items;
        }


        protected CollectionType _items;


        private Type _typeArgument;
    }
}
