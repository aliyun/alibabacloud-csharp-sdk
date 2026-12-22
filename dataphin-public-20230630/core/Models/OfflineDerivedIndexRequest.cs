// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class OfflineDerivedIndexRequest : TeaModel {
        /// <summary>
        /// <para>The request command.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public OfflineDerivedIndexRequestCommand Command { get; set; }
        public class OfflineDerivedIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>The list of derived metric IDs.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("DerivedIndexIdList")]
            [Validation(Required=false)]
            public List<long?> DerivedIndexIdList { get; set; }

            /// <summary>
            /// <para>Optional. The reason for taking offline or the change description. Up to 128 characters. An empty string is used when omitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Take derived metrics offline</para>
            /// </summary>
            [NameInMap("OfflineComment")]
            [Validation(Required=false)]
            public string OfflineComment { get; set; }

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
        /// <para>The ID of the operation user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. All derived metrics must belong to this project. Basic mode operates on the production environment, and standard mode operates on the development environment. You do not need to pass Env.</para>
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
