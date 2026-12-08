// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class UpdateCrossAccountsRequest : TeaModel {
        /// <summary>
        /// <para>The cross-account management relationships to add.</para>
        /// </summary>
        [NameInMap("CreateTargets")]
        [Validation(Required=false)]
        public List<UpdateCrossAccountsRequestCreateTargets> CreateTargets { get; set; }
        public class UpdateCrossAccountsRequestCreateTargets : TeaModel {
            /// <summary>
            /// <para>The ID of the cross-account management target.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123***7890</para>
            /// </summary>
            [NameInMap("TargetId")]
            [Validation(Required=false)]
            public string TargetId { get; set; }

            /// <summary>
            /// <para>The type of the cross-account management target.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCOUNT</para>
            /// </summary>
            [NameInMap("TargetType")]
            [Validation(Required=false)]
            public string TargetType { get; set; }

        }

        /// <summary>
        /// <para>The cross-account management relationships to remove.</para>
        /// </summary>
        [NameInMap("DeleteTargets")]
        [Validation(Required=false)]
        public List<UpdateCrossAccountsRequestDeleteTargets> DeleteTargets { get; set; }
        public class UpdateCrossAccountsRequestDeleteTargets : TeaModel {
            /// <summary>
            /// <para>The ID of the cross-account management target.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123***7890</para>
            /// </summary>
            [NameInMap("TargetId")]
            [Validation(Required=false)]
            public string TargetId { get; set; }

            /// <summary>
            /// <para>The type of the cross-account management target.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCOUNT</para>
            /// </summary>
            [NameInMap("TargetType")]
            [Validation(Required=false)]
            public string TargetType { get; set; }

        }

    }

}
