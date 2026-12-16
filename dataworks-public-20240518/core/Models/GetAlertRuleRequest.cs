// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert rule to query, specified as a string. You can obtain the ID from the PagingInfo.AlertRules[].Id parameter in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListAlertRules">ListAlertRules</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>28547072</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

    }

}
