// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The data quality rule template.</para>
        /// </summary>
        [NameInMap("DataQualityTemplate")]
        [Validation(Required=false)]
        public GetDataQualityTemplateResponseBodyDataQualityTemplate DataQualityTemplate { get; set; }
        public class GetDataQualityTemplateResponseBodyDataQualityTemplate : TeaModel {
            /// <summary>
            /// <para>The creation time of the rule template. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1606724043000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The creator of the data quality rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>238428342865</para>
            /// </summary>
            [NameInMap("CreateUser")]
            [Validation(Required=false)]
            public string CreateUser { get; set; }

            /// <summary>
            /// <para>The ID of the data quality rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USER_DEFINED:2001</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The last modification time of the rule template. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1606724043000</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The user who last updated the data quality rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>238428342865</para>
            /// </summary>
            [NameInMap("ModifyUser")]
            [Validation(Required=false)]
            public string ModifyUser { get; set; }

            /// <summary>
            /// <para>The owner of the data quality rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>238428342865</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The project ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>97535</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The specific configurations of the data quality rule template. For more information, see <a href="https://help.aliyun.com/document_detail/2963394.html">Data quality spec configuration instructions</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name: Order table row count check
            /// catalog: Data quality/Completeness
            /// assertion: &quot;row_count &gt; 0&quot;</para>
            /// </summary>
            [NameInMap("Spec")]
            [Validation(Required=false)]
            public string Spec { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc14115***159376359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
