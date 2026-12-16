// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DeleteDataQualityAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data quality monitoring alert rule. You can obtain the ID from the <c>PageInfo.DataQualityAlertRules[].Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityAlertRules">ListDataQualityAlertRules</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>446899</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
