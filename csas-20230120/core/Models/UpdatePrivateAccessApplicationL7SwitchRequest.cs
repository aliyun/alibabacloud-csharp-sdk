// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class UpdatePrivateAccessApplicationL7SwitchRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the internal access application. Required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pa-application-e12860ef6c48****</para>
        /// </summary>
        [NameInMap("ApplicationId")]
        [Validation(Required=false)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// <para>The device tag marking switch. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Disabled</para>
        /// </summary>
        [NameInMap("DevTagMarkStatus")]
        [Validation(Required=false)]
        public string DevTagMarkStatus { get; set; }

        /// <summary>
        /// <para>The download audit switch for sensitive applications. Optional. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Disabled</para>
        /// </summary>
        [NameInMap("DownloadAuditStatus")]
        [Validation(Required=false)]
        public string DownloadAuditStatus { get; set; }

        /// <summary>
        /// <para>The port ranges for the internal access application. Multiple port ranges must not be duplicated or overlap. You can specify up to 50 port ranges. This parameter takes effect and is verified only when Status is set to <b>Enabled</b>. If this parameter is not specified or an empty set is specified when Status is set to <b>Enabled</b>, the default ports 80, 443, 8080, and 465 are used. The effective ports are the intersection of the ports specified in this request and the configured port ranges of the internal access application.</para>
        /// </summary>
        [NameInMap("PortRanges")]
        [Validation(Required=false)]
        public List<UpdatePrivateAccessApplicationL7SwitchRequestPortRanges> PortRanges { get; set; }
        public class UpdatePrivateAccessApplicationL7SwitchRequestPortRanges : TeaModel {
            /// <summary>
            /// <para>The start port. The value must be less than or equal to the end port.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("Begin")]
            [Validation(Required=false)]
            public int? Begin { get; set; }

            /// <summary>
            /// <para>The end port. The value must be greater than or equal to the start port.</para>
            /// 
            /// <b>Example:</b>
            /// <para>81</para>
            /// </summary>
            [NameInMap("End")]
            [Validation(Required=false)]
            public int? End { get; set; }

        }

        /// <summary>
        /// <para>The source IP marking switch. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Disabled</para>
        /// </summary>
        [NameInMap("SrcIpMarkStatus")]
        [Validation(Required=false)]
        public string SrcIpMarkStatus { get; set; }

        /// <summary>
        /// <para>The master switch for the Layer 7 access switch of the internal access application. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// <para>When this parameter is set to <b>Disabled</b>, PortRanges is neither verified nor saved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The request timeout period in seconds. Valid values: 1 to 3600. Default value: 60. If this parameter is not specified or an invalid value is specified, the default value 60 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("TimeoutSec")]
        [Validation(Required=false)]
        public int? TimeoutSec { get; set; }

        /// <summary>
        /// <para>The URL list type of the application, which takes effect for all rule groups. Allow indicates a whitelist, which allows only requests that match any rule group. Block indicates a blacklist, which blocks only requests that match any rule group. If no valid rules exist, access is not restricted. If this parameter is not specified, the original list type is retained. For the first configuration, the default value is Allow.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Allow</para>
        /// </summary>
        [NameInMap("UrlAccessMode")]
        [Validation(Required=false)]
        public string UrlAccessMode { get; set; }

        /// <summary>
        /// <para>The URL access whitelist rules for the application. You can specify up to 20 rule groups. The size of the JSON-serialized string cannot exceed 2,048 bytes. This parameter takes effect only when Status is set to Enabled. A request passes the URL check only when both the path and the method match any rule group. Otherwise, the request is blocked. Requests that are already blocked by access policies are not allowed even if they pass the URL check. If this parameter is not specified or an empty array is specified, the original rules are cleared. The rules are also cleared when Status is set to Disabled.</para>
        /// </summary>
        [NameInMap("UrlAccessPaths")]
        [Validation(Required=false)]
        public List<UpdatePrivateAccessApplicationL7SwitchRequestUrlAccessPaths> UrlAccessPaths { get; set; }
        public class UpdatePrivateAccessApplicationL7SwitchRequestUrlAccessPaths : TeaModel {
            /// <summary>
            /// <para>The list of HTTP request methods allowed for the paths in this group. You can specify up to 7 methods. If this parameter is not specified or an empty array is specified, the request methods are not restricted.</para>
            /// </summary>
            [NameInMap("AllowMethods")]
            [Validation(Required=false)]
            public List<string> AllowMethods { get; set; }

            /// <summary>
            /// <para>The list of URL paths allowed for access in this group. You must specify at least 1 path and up to 20 paths. The paths match the path part of the request, excluding the protocol, domain name, and query parameters.</para>
            /// </summary>
            [NameInMap("Urls")]
            [Validation(Required=false)]
            public List<string> Urls { get; set; }

        }

        /// <summary>
        /// <para>The list of URL access rule groups for the application, committed as a JSON array. You can specify up to 20 groups. This parameter takes effect only when application access hardening is enabled. A request matches a rule group only when both the request path and the request method meet the conditions of the same group. Do not specify this parameter and UrlAccessPaths at the same time. If you specify an empty array, omit both path parameters, or disable application access hardening, the original rules are cleared.</para>
        /// </summary>
        [NameInMap("UrlAccessPathsV2")]
        [Validation(Required=false)]
        public List<UpdatePrivateAccessApplicationL7SwitchRequestUrlAccessPathsV2> UrlAccessPathsV2 { get; set; }
        public class UpdatePrivateAccessApplicationL7SwitchRequestUrlAccessPathsV2 : TeaModel {
            /// <summary>
            /// <para>The list of HTTP request methods to match in this group. A whitelist allows only matched requests, and a blacklist blocks matched requests. If only paths are specified, all request methods are matched. If both paths and request methods are empty, this group is ignored.</para>
            /// </summary>
            [NameInMap("AllowMethods")]
            [Validation(Required=false)]
            public List<string> AllowMethods { get; set; }

            /// <summary>
            /// <para>The list of URL paths in this group. The number of paths in each group cannot exceed the value of UrlAccessPathLimit, and you can specify up to 20 wildcard paths. If only request methods are specified, all paths are matched.</para>
            /// </summary>
            [NameInMap("Urls")]
            [Validation(Required=false)]
            public List<string> Urls { get; set; }

        }

        /// <summary>
        /// <para>The user marking switch. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("UserMarkStatus")]
        [Validation(Required=false)]
        public string UserMarkStatus { get; set; }

        /// <summary>
        /// <para>The host anti-bypass switch. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enabled</b>: Enabled.</description></item>
        /// <item><description><b>Disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("ZeroTrustStatus")]
        [Validation(Required=false)]
        public string ZeroTrustStatus { get; set; }

    }

}
