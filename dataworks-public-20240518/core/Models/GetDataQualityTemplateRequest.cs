// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data quality rule template. You can use the <c>Id</c> returned when the template is created, or obtain it from <c>PageInfo.DataQualityTemplates[].Id</c> in the response of <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityTemplates">ListDataQualityTemplates</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>USER_DEFINED:2001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

    }

}
