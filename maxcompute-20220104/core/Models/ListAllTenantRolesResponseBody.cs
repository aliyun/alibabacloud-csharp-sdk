// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAllTenantRolesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tenant roles.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAllTenantRolesResponseBodyData Data { get; set; }
        public class ListAllTenantRolesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The existing roles in the tenant.</para>
            /// </summary>
            [NameInMap("roles")]
            [Validation(Required=false)]
            public List<ListAllTenantRolesResponseBodyDataRoles> Roles { get; set; }
            public class ListAllTenantRolesResponseBodyDataRoles : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// </summary>
                [NameInMap("acl")]
                [Validation(Required=false)]
                [Obsolete]
                public ListAllTenantRolesResponseBodyDataRolesAcl Acl { get; set; }
                public class ListAllTenantRolesResponseBodyDataRolesAcl : TeaModel {
                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("function")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclFunction> Function { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclFunction : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("instance")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclInstance> Instance { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclInstance : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("package")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclPackage> Package { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclPackage : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("project")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclProject> Project { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclProject : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("resource")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclResource> Resource { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclResource : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// </summary>
                    [NameInMap("table")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public List<ListAllTenantRolesResponseBodyDataRolesAclTable> Table { get; set; }
                    public class ListAllTenantRolesResponseBodyDataRolesAclTable : TeaModel {
                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// </summary>
                        [NameInMap("actions")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public List<string> Actions { get; set; }

                        /// <term><b>Obsolete</b></term>
                        /// 
                        /// <summary>
                        /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>null</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        [Obsolete]
                        public string Name { get; set; }

                    }

                }

                /// <summary>
                /// <para>The name of the tenant role. You can query the name by calling ListAllTenantRoles.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_reader</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. Query policies by calling GetTenantRolePolicy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("policy")]
                [Validation(Required=false)]
                [Obsolete]
                public string Policy { get; set; }

                /// <summary>
                /// <para>The role type. A value of admin indicates an administrator role, and a value of resource indicates a resource role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>resource</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The unique ID of the API request. You can provide this ID to troubleshoot API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
