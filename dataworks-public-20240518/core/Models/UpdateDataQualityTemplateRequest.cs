// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateDataQualityTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the custom rule template. You can obtain the ID from the <c>PageInfo.DataQualityTemplates[].Id</c> parameter in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityTemplates">ListDataQualityTemplates</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>USER_DEFINED:2001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The account ID of the owner.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95279527****</para>
        /// </summary>
        [NameInMap("Owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>The project ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100001</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The rule template configuration, passed as a string in YAML format. For more information about the configuration items, see <a href="https://help.aliyun.com/document_detail/2963394.html">Data quality spec configuration</a>.</para>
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

}
