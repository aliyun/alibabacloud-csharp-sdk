// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetLineageLogicalObjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The current logical information of the lineage object. If no matching metadata is found, only the object type is returned and the other names are left empty.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetLineageLogicalObjectResponseBodyData Data { get; set; }
        public class GetLineageLogicalObjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the catalog to which the object belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>adb</para>
            /// </summary>
            [NameInMap("Catalog")]
            [Validation(Required=false)]
            public string Catalog { get; set; }

            /// <summary>
            /// <para>The logical name of the column. This field is empty when a table or view is queried.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order_id</para>
            /// </summary>
            [NameInMap("Column")]
            [Validation(Required=false)]
            public string Column { get; set; }

            /// <summary>
            /// <para>The object type. A value of TABLE indicates a table, TABLE_COLUMN indicates a column in a table, VIEW indicates a view, and VIEW_COLUMN indicates a column in a view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE_COLUMN</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

            /// <summary>
            /// <para>The name of the database to which the object belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("Schema")]
            [Validation(Required=false)]
            public string Schema { get; set; }

            /// <summary>
            /// <para>The name of the table or view that corresponds to the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>orders</para>
            /// </summary>
            [NameInMap("Table")]
            [Validation(Required=false)]
            public string Table { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
