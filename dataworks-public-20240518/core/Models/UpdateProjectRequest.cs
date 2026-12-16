// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateProjectRequest : TeaModel {
        /// <summary>
        /// <para>The description of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Financial analysis group project data development</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable an independent development environment. Set this parameter to true to upgrade a workspace in basic mode to standard mode and enable an independent development environment. The development environment of a workspace in standard mode cannot be disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DevEnvironmentEnabled")]
        [Validation(Required=false)]
        public bool? DevEnvironmentEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to disable the development role. Set this parameter to false to enable the development role, which allows users to edit workflows and code. After the development role is enabled, it cannot be disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DevRoleDisabled")]
        [Validation(Required=false)]
        public bool? DevRoleDisabled { get; set; }

        /// <summary>
        /// <para>The display name of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sora financial analysis Space</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace to update. You can obtain the ID from the PagingInfo.Projects[].Id field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListProjects">ListProjects</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Platform for AI (PAI) task scheduling. A value of true indicates that PAI task scheduling is enabled. A value of false indicates that PAI task scheduling is disabled. Before you enable this feature for the first time, PAI must be activated for the current DataWorks tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PaiTaskEnabled")]
        [Validation(Required=false)]
        public bool? PaiTaskEnabled { get; set; }

        /// <summary>
        /// <para>Disables or enables the workspace. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Available: enables the workspace.</para>
        /// </description></item>
        /// <item><description><para>Forbidden: disables the workspace.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Forbidden</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
