// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodContextLogsRequest : TeaModel {
        /// <summary>
        /// <para>The number of preceding log entries to retrieve. Default value: 25. The value must be in the range of [0, 100).</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("BackLines")]
        [Validation(Required=false)]
        public int? BackLines { get; set; }

        /// <summary>
        /// <para>The number of subsequent log entries to retrieve. Default value: 100. The value must be in the range of [0, 100).</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("ForwardLines")]
        [Validation(Required=false)]
        public int? ForwardLines { get; set; }

        /// <summary>
        /// <para>The ID of the log entry.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4|xxxxxx|x|x%xxxxxx-x</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The parameter used to determine whether to truncate logs. If IgnoreTruncate is set to false, single log entries longer than a certain threshold in the returned logs are truncated. If IgnoreTruncate is set to true, none of the returned logs are truncated, but the logs may be returned early.</para>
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
