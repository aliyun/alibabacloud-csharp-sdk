// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateAlertRuleTemplateArmsSyncRequest : TeaModel {
        /// <summary>
        /// <para>The business source (monitoring type). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CI: CloudInsight.</description></item>
        /// <item><description>CMS_ENT: Hybrid Cloud Monitoring.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CMS_ENT</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region ID used to synchronize ARMS alert rule templates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("syncRegionId")]
        [Validation(Required=false)]
        public string SyncRegionId { get; set; }

    }

}
