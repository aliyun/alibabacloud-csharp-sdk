// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetLineageObjectNameResponseBody : TeaModel {
        /// <summary>
        /// <para>The canonical physical identifier and object type of the lineage object.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetLineageObjectNameResponseBodyData Data { get; set; }
        public class GetLineageObjectNameResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The canonical physical identifier of the lineage object, which can be used as the ObjectName parameter in the GetLineageEdges or GetLineageLogicalObject operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE_COLUMN.adb.123456.col_1</para>
            /// </summary>
            [NameInMap("ObjectName")]
            [Validation(Required=false)]
            public string ObjectName { get; set; }

            /// <summary>
            /// <para>The query granularity. A value of TABLE indicates a table or view, and a value of COLUMN indicates a column in a table or view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COLUMN</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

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
