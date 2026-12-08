// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class CreatePrivateAccessApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The application address groups. This parameter is required when ConfigMode is set to Precise. This parameter cannot be specified when ConfigMode is set to an empty string.</para>
        /// </summary>
        [NameInMap("AddressGroups")]
        [Validation(Required=false)]
        public List<AddressGroup> AddressGroups { get; set; }

        /// <summary>
        /// <para>The collection of private access application addresses. You can enter up to 1,000 private access application addresses.</para>
        /// </summary>
        [NameInMap("Addresses")]
        [Validation(Required=false)]
        public List<string> Addresses { get; set; }

        /// <summary>
        /// <para>The browser access status of the private access application. After you enable this feature, you can access the private access application without a client. Default value: <b>Disabled</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: enabled.</description></item>
        /// <item><description><b>Disabled</b>: disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Disabled</para>
        /// </summary>
        [NameInMap("BrowserAccessStatus")]
        [Validation(Required=false)]
        public string BrowserAccessStatus { get; set; }

        /// <summary>
        /// <para>The configuration mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Empty string: the default mode.</description></item>
        /// <item><description>Precise: the precise mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Precise</para>
        /// </summary>
        [NameInMap("ConfigMode")]
        [Validation(Required=false)]
        public string ConfigMode { get; set; }

        /// <summary>
        /// <para>The description of the private access application. The description must be 1 to 128 characters in length, and can contain Chinese characters, uppercase and lowercase letters, digits, periods (.), underscores (_), hyphens (-), and spaces.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a private access application</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The health check configuration. This parameter is required when HealthCheckMode is set to Continuous. This parameter cannot be specified when HealthCheckMode is set to OnAccess.</para>
        /// </summary>
        [NameInMap("HealthCheckConfig")]
        [Validation(Required=false)]
        public HealthCheckConfig HealthCheckConfig { get; set; }

        /// <summary>
        /// <para>The health check mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OnAccess: Checks upon access without proactive probing.</description></item>
        /// <item><description>Continuous: Performs continuous checks and periodically probes based on the configurations in HealthCheckConfig.
        /// If this parameter is left empty, the default value is OnAccess. If the application addresses include wildcard domain names or CIDR blocks, or if the number of application addresses exceeds 10, only OnAccess is supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OnAccess</para>
        /// </summary>
        [NameInMap("HealthCheckMode")]
        [Validation(Required=false)]
        public string HealthCheckMode { get; set; }

        /// <summary>
        /// <para>The application configuration in browser access mode.</para>
        /// </summary>
        [NameInMap("L7Config")]
        [Validation(Required=false)]
        public PAL7Config L7Config { get; set; }

        /// <summary>
        /// <para>The prefix of the mapped proxy domain name in browser access mode. The prefix must be 3 to 20 characters in length, and can contain lowercase letters, digits, and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>app-sample</para>
        /// </summary>
        [NameInMap("L7ProxyDomainAutomaticPrefix")]
        [Validation(Required=false)]
        public string L7ProxyDomainAutomaticPrefix { get; set; }

        /// <summary>
        /// <para>The custom proxy domain name in browser access mode. The value must be a valid domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>app1.example.com</para>
        /// </summary>
        [NameInMap("L7ProxyDomainCustom")]
        [Validation(Required=false)]
        public string L7ProxyDomainCustom { get; set; }

        /// <summary>
        /// <para>The name of the private access application. The name must be 1 to 128 characters in length, and can contain Chinese characters, uppercase and lowercase letters, digits, periods (.), underscores (_), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>private_access_application_name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The collection of port ranges for the private access application. You can enter up to 65,535 port ranges. Multiple port ranges cannot be duplicate or overlap.</para>
        /// </summary>
        [NameInMap("PortRanges")]
        [Validation(Required=false)]
        public List<CreatePrivateAccessApplicationRequestPortRanges> PortRanges { get; set; }
        public class CreatePrivateAccessApplicationRequestPortRanges : TeaModel {
            /// <summary>
            /// <para>The start port. The value must be less than or equal to the end port.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("Begin")]
            [Validation(Required=false)]
            public int? Begin { get; set; }

            /// <summary>
            /// <para>The end port. The value must be greater than or equal to the start port.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>81</para>
            /// </summary>
            [NameInMap("End")]
            [Validation(Required=false)]
            public int? End { get; set; }

        }

        /// <summary>
        /// <para>The display tags for the application portal by client type. If Web is selected, the application must be configured with only one address and one port.</para>
        /// </summary>
        [NameInMap("PortalDisplay")]
        [Validation(Required=false)]
        public CreatePrivateAccessApplicationRequestPortalDisplay PortalDisplay { get; set; }
        public class CreatePrivateAccessApplicationRequestPortalDisplay : TeaModel {
            /// <summary>
            /// <para>Specifies whether to display the application on the desktop client portal.</para>
            /// </summary>
            [NameInMap("Client")]
            [Validation(Required=false)]
            public bool? Client { get; set; }

            /// <summary>
            /// <para>Specifies whether to display the application on the mobile client portal.</para>
            /// </summary>
            [NameInMap("Mobile")]
            [Validation(Required=false)]
            public bool? Mobile { get; set; }

            /// <summary>
            /// <para>Specifies whether to display the application on the web portal.</para>
            /// </summary>
            [NameInMap("Web")]
            [Validation(Required=false)]
            public bool? Web { get; set; }

        }

        /// <summary>
        /// <para>The protocol of the private access application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>All</b>: all protocols.</description></item>
        /// <item><description><b>TCP</b></description></item>
        /// <item><description><b>UDP</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>All</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The status of the private access application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: enabled.</description></item>
        /// <item><description><b>Disabled</b>: disabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The collection of private access tag IDs. You can associate up to six custom private access tags with a single private access application.</para>
        /// </summary>
        [NameInMap("TagIds")]
        [Validation(Required=false)]
        public List<string> TagIds { get; set; }

        /// <summary>
        /// <para>The configuration for unauthorized application access requests.</para>
        /// </summary>
        [NameInMap("UnauthorizedAccessConfig")]
        [Validation(Required=false)]
        public PAApplicationUnauthorizedAccessConfig UnauthorizedAccessConfig { get; set; }

    }

}
