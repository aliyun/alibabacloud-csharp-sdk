// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class UpdateAppKeyStateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the public DNS AppKey to query or operate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456_789012</para>
        /// </summary>
        [NameInMap("AppKeyId")]
        [Validation(Required=false)]
        public string AppKeyId { get; set; }

        /// <summary>
        /// <para>Specifies the language for requests and responses. Valid values: zh for Chinese, en for English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The target status of the AppKey. Valid values: OPENED indicates that the AppKey is enabled, and CLOSED indicates that the AppKey is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OPENED</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
