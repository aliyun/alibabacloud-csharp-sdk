// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListTenantObjectBindingsByAsyncResponseBody : TeaModel {
        /// <summary>
        /// <para>The binding query results and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListTenantObjectBindingsByAsyncResponseBodyData Data { get; set; }
        public class ListTenantObjectBindingsByAsyncResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pagination cursor for the next page. This field is empty when no subsequent records exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>next-page-token</para>
            /// </summary>
            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            /// <summary>
            /// <para>The actual number of bindings returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

            /// <summary>
            /// <para>The list of bindings on the current page.</para>
            /// </summary>
            [NameInMap("values")]
            [Validation(Required=false)]
            public List<ListTenantObjectBindingsByAsyncResponseBodyDataValues> Values { get; set; }
            public class ListTenantObjectBindingsByAsyncResponseBodyDataValues : TeaModel {
                /// <summary>
                /// <para>The name of the tenant resource bound to the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_quota</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project bound to the resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The security configurations of the bound project. This field may be returned when querying projects bound to a resource.</para>
                /// </summary>
                [NameInMap("securityProperties")]
                [Validation(Required=false)]
                public ListTenantObjectBindingsByAsyncResponseBodyDataValuesSecurityProperties SecurityProperties { get; set; }
                public class ListTenantObjectBindingsByAsyncResponseBodyDataValuesSecurityProperties : TeaModel {
                    /// <summary>
                    /// <para>Indicates whether download permission control is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enableDownloadPrivilege")]
                    [Validation(Required=false)]
                    public bool? EnableDownloadPrivilege { get; set; }

                    /// <summary>
                    /// <para>Indicates whether RAM resource-level access control is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enableRAMResourceAccessControl")]
                    [Validation(Required=false)]
                    public bool? EnableRAMResourceAccessControl { get; set; }

                    /// <summary>
                    /// <para>Indicates whether tenant resource access control is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enableTenantResourceAccessControl")]
                    [Validation(Required=false)]
                    public bool? EnableTenantResourceAccessControl { get; set; }

                    /// <summary>
                    /// <para>Indicates whether label-based access control is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("labelSecurity")]
                    [Validation(Required=false)]
                    public bool? LabelSecurity { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the object creator has access permissions for the objects they create.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("objectCreatorHasAccessPermission")]
                    [Validation(Required=false)]
                    public bool? ObjectCreatorHasAccessPermission { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the object creator has grant permissions for the objects they create.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("objectCreatorHasGrantPermission")]
                    [Validation(Required=false)]
                    public bool? ObjectCreatorHasGrantPermission { get; set; }

                    /// <summary>
                    /// <para>The project protection configurations and exception policies.</para>
                    /// </summary>
                    [NameInMap("projectProtection")]
                    [Validation(Required=false)]
                    public ListTenantObjectBindingsByAsyncResponseBodyDataValuesSecurityPropertiesProjectProtection ProjectProtection { get; set; }
                    public class ListTenantObjectBindingsByAsyncResponseBodyDataValuesSecurityPropertiesProjectProtection : TeaModel {
                        /// <summary>
                        /// <para>The exception policy for project protection, represented as a JSON string.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;Version&quot;:&quot;1&quot;,&quot;Statement&quot;:[]}</para>
                        /// </summary>
                        [NameInMap("exceptionPolicy")]
                        [Validation(Required=false)]
                        public string ExceptionPolicy { get; set; }

                        /// <summary>
                        /// <para>Indicates whether project protection is enabled.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("protected")]
                        [Validation(Required=false)]
                        public bool? Protected { get; set; }

                    }

                    /// <summary>
                    /// <para>Indicates whether ACL authorization is enabled. A value of true indicates that it is enabled, and a value of false indicates that it is disabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("usingAcl")]
                    [Validation(Required=false)]
                    public bool? UsingAcl { get; set; }

                    /// <summary>
                    /// <para>Indicates whether policy authorization is enabled. A value of true indicates that it is enabled, and a value of false indicates that it is disabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("usingPolicy")]
                    [Validation(Required=false)]
                    public bool? UsingPolicy { get; set; }

                }

                /// <summary>
                /// <para>The current status of the bound project. A value of AVAILABLE indicates that the project is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The type of the returned object. The specific meaning depends on the query dimension. When projects are queried by resource, the project type is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MANAGED</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which can be used to locate server-side call logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EFAB5AA9-394A-5B28-81FB-A32F03C4DD13</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
