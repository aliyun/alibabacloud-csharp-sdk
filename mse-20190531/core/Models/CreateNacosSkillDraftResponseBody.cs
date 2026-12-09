// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class CreateNacosSkillDraftResponseBody : TeaModel {
        /// <summary>
        /// <para>The version number of the skill draft created in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.0.2</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A21B08-0DD9-56B1-8946-3A0BB16A113E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
