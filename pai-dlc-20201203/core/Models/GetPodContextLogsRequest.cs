// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodContextLogsRequest : TeaModel {
        /// <summary>
        /// <para>The number of log entries to retrieve before the specified log entry. Default value: 25. The value must be in the range of [0, 100).</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("BackLines")]
        [Validation(Required=false)]
        public int? BackLines { get; set; }

        /// <summary>
        /// <para>The number of log entries to retrieve after the specified log entry. Default value: 100. The value must be in the range of [0, 100).</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("ForwardLines")]
        [Validation(Required=false)]
        public int? ForwardLines { get; set; }

        /// <summary>
        /// <para>The ID of the log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4|xxxxxx|x|x%xxxxxx-x</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore log truncation. If this parameter is set to false, single log entries that exceed a specific threshold are truncated in the response. If this parameter is set to true, no log entries are truncated, but the logs may be returned early.</para>
        /// </summary>
        [NameInMap("IgnoreTruncate")]
        [Validation(Required=false)]
        public bool? IgnoreTruncate { get; set; }

        /// <summary>
        /// <para>The temporary token used for authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9*****</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
