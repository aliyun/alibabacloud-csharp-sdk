// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitMediaAiAnalysisJobRequest : TeaModel {
        /// <summary>
        /// <para>The media asset analysis parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;nlpParams&quot;:{&quot;sourceLanguage&quot;:&quot;cn&quot;,&quot;diarizationEnabled&quot;:true,&quot;speakerCount&quot;:0,&quot;summarizationEnabled&quot;:false,&quot;translationEnabled&quot;:false}}</para>
        /// </summary>
        [NameInMap("AnalysisParams")]
        [Validation(Required=false)]
        public string AnalysisParams { get; set; }

        /// <summary>
        /// <para>The input media. Only OSS URLs and media asset IDs in the same region are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MediaType&quot;:&quot;video&quot;,&quot;Media&quot;:&quot;<a href="https://your-bucket.oss-cn-shanghai.aliyuncs.com/your_movie.mp4%22%7D">https://your-bucket.oss-cn-shanghai.aliyuncs.com/your_movie.mp4&quot;}</a>
        /// or
        /// {&quot;Type&quot;:&quot;Media&quot;,&quot;Media&quot;:&quot;adbf5a778175ee757c34d0eba4******&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The custom settings in JSON format. The maximum length is 512 bytes. <a href="https://help.aliyun.com/document_detail/451631.html">Custom callback URL configuration</a> is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="https://xx.com/xx%22%7D">https://xx.com/xx&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
