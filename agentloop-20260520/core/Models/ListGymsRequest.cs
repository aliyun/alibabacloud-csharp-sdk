// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListGymsRequest : TeaModel {
        /// <summary>
        /// <para>The desired O&amp;M state used for filtering. Valid values: active, draining, and disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("desiredState")]
        [Validation(Required=false)]
        public string DesiredState { get; set; }

        /// <summary>
        /// <para>The keyword used to match the displayName or gymId. Maximum length: 64 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Q&amp;A</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of training gyms to return per page. Valid values: 1 to 100. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token returned from the previous request. Omit this parameter for the first request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg5MA==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The running status used for filtering. The value is case-insensitive. Valid values: pending, online, degraded, and offline.</para>
        /// 
        /// <b>Example:</b>
        /// <para>online</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The type of the training gym used for filtering. Currently, only local_gym is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>local_gym</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
