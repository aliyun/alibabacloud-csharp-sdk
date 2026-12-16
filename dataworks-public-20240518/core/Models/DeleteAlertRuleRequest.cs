// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DeleteAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert rule to delete. You can obtain the ID from the <c>PagingInfo.AlertRules[].Id</c> field returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListAlertRules">ListAlertRules</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>105412</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
