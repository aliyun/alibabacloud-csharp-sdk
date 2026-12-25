// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAlertRuleTemplateArmsCountRequest : TeaModel {
        /// <summary>
        /// <para>The optional language identifier. The number of templates is calculated based on the current account and the ARMS source region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The ID of the source region where the ARMS alert rule templates to be queried are located. If this parameter is not specified, <c>cn-hangzhou</c> is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("syncRegionId")]
        [Validation(Required=false)]
        public string SyncRegionId { get; set; }

    }

}
