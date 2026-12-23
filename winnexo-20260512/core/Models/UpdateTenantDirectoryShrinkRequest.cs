// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class UpdateTenantDirectoryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The platform application credential. Pass this parameter when using the application proxy mode, and specify the operator by using opsUserId or opsUserCode based on the application configuration. Do not use real credentials in logs or public examples.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to generate AI version summaries for subsequent content updates. Valid values: true: enabled. false: disabled. If this parameter is omitted or set to null, the configuration is not modified. Disabling this feature does not delete existing summaries. This parameter is supported only for standard enterprise knowledge base root directories.</para>
        /// </summary>
        [NameInMap("changeRecordEnabled")]
        [Validation(Required=false)]
        public bool? ChangeRecordEnabled { get; set; }

        /// <summary>
        /// <para>The new directory description. If this parameter is omitted or set to null, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Team product materials and operation guides</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The business ID of the enterprise knowledge base directory for the current tenant. This is not an internal primary key. When digital employee associations or version summary configurations are included, the target must be a standard enterprise knowledge base root directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kb-example</para>
        /// </summary>
        [NameInMap("directoryId")]
        [Validation(Required=false)]
        public string DirectoryId { get; set; }

        /// <summary>
        /// <para>The new directory name. The name can be up to 256 characters in length. If this parameter is omitted or set to null, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product Knowledge Base</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The digital employee association mode. Valid values: ALL: indicates that the directory is visible to all digital employees, and operatingObjectNames can only be omitted, set to null, or set to an empty array. SPECIFIED: indicates that the directory is associated based on a list, and operatingObjectNames must be explicitly provided. An empty array indicates that no employees are associated. If this parameter is omitted or set to null, the association configuration is not modified. This parameter is supported only for standard enterprise knowledge base root directories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPECIFIED</para>
        /// </summary>
        [NameInMap("ooVisibilityMode")]
        [Validation(Required=false)]
        public string OoVisibilityMode { get; set; }

        /// <summary>
        /// <para>The list of internal names of the specified associated digital employees. This parameter must be used together with ooVisibilityMode. This parameter is required when ooVisibilityMode is set to SPECIFIED. An empty array indicates that all associations are cleared. When ooVisibilityMode is set to ALL, this parameter can only be omitted, set to null, or set to an empty array. A maximum of 100 items are allowed. Each item must be 1 to 256 characters in length after leading and trailing spaces are removed. The server validates that the employees exist and are available in the current tenant, and fully replaces the associations after deduplication.</para>
        /// </summary>
        [NameInMap("operatingObjectNames")]
        [Validation(Required=false)]
        public string OperatingObjectNamesShrink { get; set; }

        /// <summary>
        /// <para>The unique code of the proxied user within the tenant. This parameter is used only when the identity mapping mode of the application credential is source_uid. You cannot use this parameter to bypass tenant or knowledge base permission validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The ID of the proxied WINNEXO platform user. This parameter is used only when the identity mapping mode of the application credential is winnexo_uid. You cannot use this parameter to bypass tenant or knowledge base permission validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The internal primary key of the new parent folder. If this parameter is omitted or set to null, the original parent folder is retained. If a non-null value is passed, knowledge base management permissions on the knowledge base to which the target parent folder belongs are required. This parameter cannot be committed together with digital employee associate or version summary configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("parentId")]
        [Validation(Required=false)]
        public long? ParentId { get; set; }

        /// <summary>
        /// <para>The new directory path. If this parameter is omitted or set to null, a new path is not explicitly specified and is processed by the directory service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/Product Knowledge Base</para>
        /// </summary>
        [NameInMap("path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. This parameter is used for tenant routing in public requests. The server authentication chain validates access permissions based on this parameter. You cannot use this parameter to access unauthorized tenants.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
