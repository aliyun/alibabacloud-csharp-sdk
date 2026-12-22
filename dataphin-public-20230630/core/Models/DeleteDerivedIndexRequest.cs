// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class DeleteDerivedIndexRequest : TeaModel {
        /// <summary>
        /// <para>The request command.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public DeleteDerivedIndexRequestCommand Command { get; set; }
        public class DeleteDerivedIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>Optional. The reason for deletion or change description. Maximum of 128 characters. An empty string is used if omitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Delete derived metric</para>
            /// </summary>
            [NameInMap("DeleteComment")]
            [Validation(Required=false)]
            public string DeleteComment { get; set; }

            /// <summary>
            /// <para>The list of derived metric IDs.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("DerivedIndexIdList")]
            [Validation(Required=false)]
            public List<long?> DerivedIndexIdList { get; set; }

        }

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
        /// <para>Required. The positive integer ID of the target project. All derived metrics must belong to this project. Basic mode operates on the production environment, and standard mode operates on the development environment. You do not need to pass the Env parameter.</para>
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
