// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateAssetAttributesRequest : TeaModel {
        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the user who performs the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>The update command.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UpdateCommand")]
        [Validation(Required=false)]
        public UpdateAssetAttributesRequestUpdateCommand UpdateCommand { get; set; }
        public class UpdateAssetAttributesRequestUpdateCommand : TeaModel {
            /// <summary>
            /// <para>The list of asset attributes to update. You can update up to 50 assets at a time.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("AssetAttributeUpdateList")]
            [Validation(Required=false)]
            public List<UpdateAssetAttributesRequestUpdateCommandAssetAttributeUpdateList> AssetAttributeUpdateList { get; set; }
            public class UpdateAssetAttributesRequestUpdateCommandAssetAttributeUpdateList : TeaModel {
                /// <summary>
                /// <para>The list of attributes to update. The same attribute code cannot be repeated. Asset and profiling report attributes are configured separately. When you modify one group, you must pass the scope options for that group. The unmodified group retains its original values.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("AttributeList")]
                [Validation(Required=false)]
                public List<UpdateAssetAttributesRequestUpdateCommandAssetAttributeUpdateListAttributeList> AttributeList { get; set; }
                public class UpdateAssetAttributesRequestUpdateCommandAssetAttributeUpdateListAttributeList : TeaModel {
                    /// <summary>
                    /// <para>The attribute code. The code is case-sensitive. You can query common attributes by calling GetAssetTypeAttributeCodes. The codes for the asset visibility scope options, user IDs, and user group IDs are shelve_view_scope_type, shelve_view_scope_user_ids, and shelve_view_scope_user_groups. The codes for the data profiling report visibility scope are profiling_report_view_scope_type, profiling_report_view_scope_user_ids, and profiling_report_view_scope_user_groups. The attribute code must match the AttributeCode returned by GetAssetTypeAttributeCodes.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>data_level</para>
                    /// </summary>
                    [NameInMap("AttributeCode")]
                    [Validation(Required=false)]
                    public string AttributeCode { get; set; }

                    /// <summary>
                    /// <para>The list of attribute values. Pass values for common attributes according to the original rules. Pass only one value for scope options. Both assets and reports support ALL_USERS_CAN_VIEW (visible to all users) and PART_USERS_CAN_VIEW (visible to some users). Only assets support PART_USERS_CAN_NOT_VIEW (invisible to some users). Only reports support ALL_USERS_CAN_NOT_VIEW (invisible to all users). The list for each group is replaced as a whole. Omitting the user or user group list is equivalent to passing an empty array [], which clears the corresponding list. For the partial users option, you must specify at least one user or user group, with a maximum of 500 items in total for each group. The all users option does not allow a non-empty list. For single-value attributes, pass one element. For multi-value attributes, you can pass multiple elements. Pass an empty array [] to clear the attribute value.</para>
                    /// <para>This parameter is required.</para>
                    /// </summary>
                    [NameInMap("Values")]
                    [Validation(Required=false)]
                    public List<string> Values { get; set; }

                }

                /// <summary>
                /// <para>The globally unique identifier (GUID) of the asset. You can obtain the GUID by calling operations such as ListCatalogAssets and GetTableColumnByTableGuids.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps.project_a.table_orders</para>
                /// </summary>
                [NameInMap("Guid")]
                [Validation(Required=false)]
                public string Guid { get; set; }

            }

        }

    }

}
