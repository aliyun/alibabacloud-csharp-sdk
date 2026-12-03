// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The configuration set information.</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public ConfigSetDetailResponseBodyDetail Detail { get; set; }
        public class ConfigSetDetailResponseBodyDetail : TeaModel {
            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a sample configuration set</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the configuration set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The associated IP pool.</para>
            /// </summary>
            [NameInMap("IpPool")]
            [Validation(Required=false)]
            public ConfigSetDetailResponseBodyDetailIpPool IpPool { get; set; }
            public class ConfigSetDetailResponseBodyDetailIpPool : TeaModel {
                /// <summary>
                /// <para>The ID of the associated IP pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
                /// </summary>
                [NameInMap("IpPoolId")]
                [Validation(Required=false)]
                public string IpPoolId { get; set; }

                /// <summary>
                /// <para>The name of the associated IP pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-ip-pool</para>
                /// </summary>
                [NameInMap("IpPoolName")]
                [Validation(Required=false)]
                public string IpPoolName { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to fall back to the public channel for sending when an issue occurs with the associated dedicated IP pool.</para>
            /// <list type="bullet">
            /// <item><description>true (Fallback): During each delivery, the system excludes dedicated IPs that are throttled or blacklisted by the destination mailbox provider, and prioritizes other available IPs in the pool. If all IPs in the pool are throttled or blacklisted by the provider, the system automatically switches to the public channel to ensure delivery success. The system automatically resumes using dedicated IPs after the throttling or blacklisting is lifted.</description></item>
            /// <item><description>false (No fallback): The system uses only the associated dedicated IP pool for sending. If IPs in the pool are throttled or blacklisted, the system continues to use them for delivery, which may cause delivery failures or delays, but ensures that the sending IP is always your dedicated IP.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsPublicChannelBackoff")]
            [Validation(Required=false)]
            public bool? IsPublicChannelBackoff { get; set; }

            /// <summary>
            /// <para>The name of the configuration set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-config</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The address validation feature options.</para>
            /// </summary>
            [NameInMap("ValidationOption")]
            [Validation(Required=false)]
            public ConfigSetDetailResponseBodyDetailValidationOption ValidationOption { get; set; }
            public class ConfigSetDetailResponseBodyDetailValidationOption : TeaModel {
                /// <summary>
                /// <para>Specifies whether the address validation feature is enabled.</para>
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
                /// <para>The list of primary recipient address validation statuses to block. Before sending an email, the system pre-validates the recipient address. Emails whose primary validation status matches a status in this list are rejected.</para>
                /// </summary>
                [NameInMap("ForbiddenStatusList")]
                [Validation(Required=false)]
                public List<string> ForbiddenStatusList { get; set; }

                /// <summary>
                /// <para>The list of secondary recipient address validation statuses to block. This list provides more fine-grained blocking control than primary statuses and takes effect as a union with ForbiddenStatusList. An email is blocked if its status matches any status in either list.</para>
                /// </summary>
                [NameInMap("ForbiddenSubStatusList")]
                [Validation(Required=false)]
                public List<string> ForbiddenSubStatusList { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2EFAAA31-5CA9-5EC6-9319-637E06782EB5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
