// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class DeleteDimTableRequest : TeaModel {
        /// <summary>
        /// <para>Optional. The reason for deletion or change description. Maximum 128 characters. An empty string is used if omitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c21c3ac0a</para>
        /// </summary>
        [NameInMap("DeleteComment")]
        [Validation(Required=false)]
        public string DeleteComment { get; set; }

        /// <summary>
        /// <para>Required. The ModelId of the dimension table. You can obtain this value from the DIM row in the response of CreateDimTable or ListLogicalTables.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223396</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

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
        /// <para>Required. The positive integer ID of the target project. In basic mode, the operation applies to the production environment. In standard mode, the operation applies to the development environment. The Env parameter is not required.</para>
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
