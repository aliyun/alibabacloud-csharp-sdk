// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetDashboardExecutionResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The ordered array of column metadata for the result set, including <c>Name</c>, <c>Type</c>, and <c>Nullable</c>. The order matches the cell order in each row of <c>Rows</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Name&quot;:&quot;dt&quot;,&quot;Type&quot;:&quot;DATE&quot;,&quot;Nullable&quot;:false},{&quot;Name&quot;:&quot;revenue&quot;,&quot;Type&quot;:&quot;DECIMAL&quot;,&quot;Nullable&quot;:false}]</para>
        /// </summary>
        [NameInMap("Columns")]
        [Validation(Required=false)]
        public List<GetDashboardExecutionResultResponseBodyColumns> Columns { get; set; }
        public class GetDashboardExecutionResultResponseBodyColumns : TeaModel {
            /// <summary>
            /// <para>The name of the query result column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>revenue</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Specifies whether the cells in this column can be <c>null</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Nullable")]
            [Validation(Required=false)]
            public bool? Nullable { get; set; }

            /// <summary>
            /// <para>The physical type of the column. Valid values: <c>STRING</c>, <c>INTEGER</c>, <c>DECIMAL</c>, <c>BOOLEAN</c>, <c>DATE</c>, and <c>DATETIME</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DECIMAL</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The opaque pagination token for the next page. This parameter is empty or not returned when all rows have been read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoicmVzdWx0In0.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identity of the request, used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The serialized two-dimensional JSON array string of the result rows for the current page. Each cell is a string, number, Boolean, or <c>null</c>. <c>DECIMAL</c> values are uniformly output as strings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[[&quot;2026-11-19&quot;,&quot;128450.5&quot;],[&quot;2026-11-20&quot;,&quot;135210.0&quot;]]</para>
        /// </summary>
        [NameInMap("Rows")]
        [Validation(Required=false)]
        public string Rows { get; set; }

        /// <summary>
        /// <para>The total number of rows in the result set for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
