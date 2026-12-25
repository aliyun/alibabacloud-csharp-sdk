// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GrantSwitchAgreementRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to agree to the data migration from the Hong Kong (China) region to the Singapore data center. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Agree.</description></item>
        /// <item><description><b>false</b>: Disagree.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsAgree")]
        [Validation(Required=false)]
        public bool? IsAgree { get; set; }

        /// <summary>
        /// <para>Specifies whether the user has confirmed the data migration from the Hong Kong (China) region to the Singapore data center. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Confirmed. The user has confirmed the data migration from the Hong Kong (China) region to the Singapore data center, and no notification pop-up is displayed subsequently.</description></item>
        /// <item><description><b>false</b>: Not confirmed. The user has not confirmed the data migration from the Hong Kong (China) region to the Singapore data center, and the notification pop-up is still displayed subsequently.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("IsConfirmed")]
        [Validation(Required=false)]
        public bool? IsConfirmed { get; set; }

        /// <summary>
        /// <para>Specifies whether to schedule the data migration from the Hong Kong (China) region to the Singapore data center within 24 hours. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Schedules the switchover within 24 hours.</description></item>
        /// <item><description><b>false</b>: Does not schedule the switchover. For users who have cloud services in the Hong Kong (China) region, data migration is automatically completed on March 5, 2026. For users who do not have cloud services in the Hong Kong (China) region, data migration is automatically completed on November 17, 2025.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsImmediate")]
        [Validation(Required=false)]
        public bool? IsImmediate { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The switchover type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sg_switch</b>: Performs data migration from the Hong Kong (China) region to the Singapore data center.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sg_switch</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
