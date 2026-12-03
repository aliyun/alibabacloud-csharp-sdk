// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetUpdateRequest : TeaModel {
        /// <summary>
        /// <para>The description of the configuration set. The description can be up to 50 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a sample configuration set</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the configuration set. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The ID of the associated IP pool. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
        /// </summary>
        [NameInMap("IpPoolId")]
        [Validation(Required=false)]
        public string IpPoolId { get; set; }

        /// <summary>
        /// <para>Specifies whether to fall back to the public channel for sending when an issue occurs with the associated dedicated IP pool.</para>
        /// <list type="bullet">
        /// <item><description>true: Falls back. The system excludes dedicated IPs that are throttled or blacklisted by the destination mailbox provider during each delivery attempt, and prioritizes other available IPs in the pool. If all IPs in the pool are throttled or blacklisted by the provider, the system automatically switches to the public channel to ensure delivery success. The system automatically resumes using dedicated IPs after the throttling or blacklisting is lifted.</description></item>
        /// <item><description>false: Does not fall back. The system uses only the associated dedicated IP pool for sending. If IPs in the pool are throttled or blacklisted, the system continues to use them, which may cause delivery failures or delays, but ensures that the sending IPs are always your dedicated IPs.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsPublicChannelBackoff")]
        [Validation(Required=false)]
        public bool? IsPublicChannelBackoff { get; set; }

        /// <summary>
        /// <para>The name of the configuration set. This parameter is required. The name can be up to 50 characters in length and must be unique.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-config</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The options for the email address validation feature.</para>
        /// </summary>
        [NameInMap("ValidationOption")]
        [Validation(Required=false)]
        public ConfigSetUpdateRequestValidationOption ValidationOption { get; set; }
        public class ConfigSetUpdateRequestValidationOption : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the email address validation feature.</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled. This corresponds to the BASIC_ONLY mode of the ValidateEmail operation.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The list of primary validation statuses for recipient addresses that need to be blocked. The system pre-validates recipient addresses before sending. Emails whose primary validation status matches any status in this list will be rejected.</para>
            /// </summary>
            [NameInMap("ForbiddenStatusList")]
            [Validation(Required=false)]
            public List<string> ForbiddenStatusList { get; set; }

            /// <summary>
            /// <para>The list of sub-statuses for recipient address validation that need to be blocked. This provides more fine-grained blocking control than primary statuses and takes effect as a union with ForbiddenStatusList. An email is blocked if it matches any status in either list.</para>
            /// </summary>
            [NameInMap("ForbiddenSubStatusList")]
            [Validation(Required=false)]
            public List<string> ForbiddenSubStatusList { get; set; }

        }

    }

}
