// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetCreateRequest : TeaModel {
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
        /// <para>The ID of the associated IP pool. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55xxxcff-ff22-4c00-854b-899xxxxxxe3a</para>
        /// </summary>
        [NameInMap("IpPoolId")]
        [Validation(Required=false)]
        public string IpPoolId { get; set; }

        /// <summary>
        /// <para>Specifies whether to fall back to the public channel when an issue occurs with the associated dedicated IP pool.</para>
        /// <list type="bullet">
        /// <item><description>true: Falls back to the public channel. During each delivery attempt, the system excludes dedicated IPs that are throttled or blacklisted by the target mailbox provider and prioritizes other available IPs in the pool. If all IPs in the pool are throttled or blacklisted by the mailbox provider, the system automatically uses the public channel to ensure the delivery success rate. The system automatically resumes using dedicated IPs after the throttling or blacklisting is lifted.</description></item>
        /// <item><description>false: Does not fall back to the public channel. The system uses only the associated dedicated IP pool. If IPs in the pool are throttled or blacklisted, the system continues to use them, which may cause delivery failures or delays but ensures that the sender IP is always your dedicated IP.</description></item>
        /// </list>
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
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("ValidationOption")]
        [Validation(Required=false)]
        public ConfigSetCreateRequestValidationOption ValidationOption { get; set; }
        public class ConfigSetCreateRequestValidationOption : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the email address validation feature.</para>
            /// <list type="bullet">
            /// <item><description>true: Enables the feature. This is equivalent to the BASIC_ONLY mode of the ValidateEmail operation.</description></item>
            /// <item><description>false: Disables the feature.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The list of primary validation statuses for recipient addresses to block. The system pre-validates recipient addresses before sending emails. Emails with a primary validation status in this list are rejected.</para>
            /// </summary>
            [NameInMap("ForbiddenStatusList")]
            [Validation(Required=false)]
            public List<string> ForbiddenStatusList { get; set; }

            /// <summary>
            /// <para>The list of sub-validation statuses for recipient addresses to block. This list provides finer-grained blocking control than the primary status list. It takes effect as a union with ForbiddenStatusList. An email is blocked if its status matches any value in either list.</para>
            /// </summary>
            [NameInMap("ForbiddenSubStatusList")]
            [Validation(Required=false)]
            public List<string> ForbiddenSubStatusList { get; set; }

        }

    }

}
