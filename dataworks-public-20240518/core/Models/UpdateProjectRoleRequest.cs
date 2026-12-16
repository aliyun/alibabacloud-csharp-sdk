// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateProjectRoleRequest : TeaModel {
        /// <summary>
        /// <para>Reserved field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000-ABCD-EFG****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The identifier of the custom role in the target workspace. You can call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListProjectRoles">ListProjectRoles</a> operation and obtain the value from <c>PagingInfo.ProjectRoles[].Code</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>base_role_xx</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of DataWorks module permissions to update. For each item, specify the module identifier <c>ModuleId</c> and the permission type <c>PermissionType</c>.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ModulePermissions")]
        [Validation(Required=false)]
        public List<UpdateProjectRoleRequestModulePermissions> ModulePermissions { get; set; }
        public class UpdateProjectRoleRequestModulePermissions : TeaModel {
            /// <summary>
            /// <para>The DataWorks module IDs are as follows:</para>
            /// <list type="bullet">
            /// <item><description>2: HoloStudio</description></item>
            /// <item><description>3: StreamStudio</description></item>
            /// <item><description>4: Deployment</description></item>
            /// <item><description>6: Data Security Guard</description></item>
            /// <item><description>7: Data Map</description></item>
            /// <item><description>8: DataService Studio</description></item>
            /// <item><description>9: Data Integration</description></item>
            /// <item><description>10: Data Modeling (DataBlau DDM)</description></item>
            /// <item><description>11: DataStudio</description></item>
            /// <item><description>12: Data Quality</description></item>
            /// <item><description>13: Data Governance Center</description></item>
            /// <item><description>14: Operation Center</description></item>
            /// <item><description>15: Resource Optimization</description></item>
            /// <item><description>16: Migration Assistant</description></item>
            /// <item><description>17: Data Analytics</description></item>
            /// <item><description>18: Approval Center</description></item>
            /// <item><description>19: Security Center</description></item>
            /// <item><description>20: Intelligent Data Modeling</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ModuleId")]
            [Validation(Required=false)]
            public long? ModuleId { get; set; }

            /// <summary>
            /// <para>The permission type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Write: Edit.</description></item>
            /// <item><description>Read: Read-only.</description></item>
            /// <item><description>NotSet: Not controlled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Write</para>
            /// </summary>
            [NameInMap("PermissionType")]
            [Validation(Required=false)]
            public string PermissionType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the DataWorks workspace. You can log on to the <a href="https://dataworks.console.aliyun.com/workspace/list">DataWorks console</a> and go to the workspace management page to obtain the ID.</para>
        /// <para>This parameter specifies the DataWorks workspace used for this API call.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>234</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
