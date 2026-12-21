// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListUserClawInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID for exact filtering. If you do not specify this parameter, all matched instances are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
        /// </summary>
        [NameInMap("ClawId")]
        [Validation(Required=false)]
        public string ClawId { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1. Note: The server currently only echoes this value and does not actually paginate the list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>A reserved parameter. The current version of the server does not use this parameter. Specifying this parameter does not take effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 20. Note: The server currently only echoes this value and does not actually paginate the list. All matched instances are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter. The system automatically retrieves it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
