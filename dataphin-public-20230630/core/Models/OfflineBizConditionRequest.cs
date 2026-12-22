// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class OfflineBizConditionRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the basic or composite business condition. You can obtain the ID from the creation result or by calling ListBizCondition.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223532</para>
        /// </summary>
        [NameInMap("BizConditionId")]
        [Validation(Required=false)]
        public long? BizConditionId { get; set; }

        /// <summary>
        /// <para>Optional. The reason for taking the business condition offline or the change description. The value can be up to 128 characters in length. If this parameter is not specified, an empty string is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c21c3ac0a</para>
        /// </summary>
        [NameInMap("OfflineComment")]
        [Validation(Required=false)]
        public string OfflineComment { get; set; }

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
        /// <para>The operating user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In basic mode, this parameter specifies the production environment. In standard mode, this parameter specifies the development environment. You do not need to specify Env.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
