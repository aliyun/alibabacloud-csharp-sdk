// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Promotion20161220.Models
{
    public class SaveCodeCommonUseLogRequest : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("codeId")]
        [Validation(Required=false)]
        public long? CodeId { get; set; }

        [NameInMap("memo")]
        [Validation(Required=false)]
        public string Memo { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("usedAliyunId")]
        [Validation(Required=false)]
        public long? UsedAliyunId { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("usedScene")]
        [Validation(Required=false)]
        public string UsedScene { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("usedTime")]
        [Validation(Required=false)]
        public string UsedTime { get; set; }

    }

}
