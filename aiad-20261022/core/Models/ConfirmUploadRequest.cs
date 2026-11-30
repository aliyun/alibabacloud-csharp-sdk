// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ConfirmUploadRequest : TeaModel {
        /// <summary>
        /// <para>上传记录业务句柄；值是服务端返回的字符串，不是自增主键。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UploadRecordId")]
        [Validation(Required=false)]
        public string UploadRecordId { get; set; }

    }

}
